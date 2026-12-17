#include "api.h"
#include "frame.h"
#include "game.h"
#include "images.h"
#include "runtime.h"
#include "textures.h"
#include "imgui.h"
#include <algorithm>
#include <cstring>
#include <cstdio>
#include <memory>
#include <string>
#include <vector>

#if defined(_WIN32)
#define EXPORT extern "C" __declspec(dllexport)
#else
#define EXPORT extern "C" __attribute__((visibility("default")))
#endif

namespace fs = std::filesystem;

namespace {
    constexpr int ElementLimit = 256;
    constexpr int TextLimit = 64 << 10;
    constexpr int PathLimit = 4096;

    enum Place { PlayerPlace, CameraPlace };
    enum Word { PlayerWord, ChildrenWord, ClipboardWord };
    enum Pointer { IsLocked, Free, Return };

    struct PartItem {
        int id;
        int shown;
        int active;
    };

    struct SavedItem {
        int id;
        int canvas;
        int active;
        float scale[3];
    };

    struct Callbacks {
        void (*log)(const char* text, int length);
        int (*send)(const char* name, const char* data, int length);
        int (*want)(const char* id, char* path, int capacity);
        int (*font)(const char* name, unsigned char* data, int capacity);
        int (*position)(int place, float* value);
        int (*word)(int word, const char* argument, char* buffer, int capacity);
        void (*copy)(const char* text);
        int (*parts)(const char* element, PartItem* items, int capacity);
        int (*hide)(const char* element, SavedItem* items, int count, int capacity);
        void (*restore)(const char* element, const SavedItem* items, int count);
        int (*cursor)(int action, int wasLocked);
        void (*suppress)();
    };

    struct CommandItem {
        float clip[4];
        uint64_t texture;
        int first;
        int count;
        int nearest;
        int unused;
    };

    struct TextureItem {
        uint64_t id;
        const unsigned char* pixels;
        int kind;
        int x;
        int y;
        int width;
        int height;
        int unused;
    };

    struct Output {
        const ImDrawVert* vertices;
        const ImDrawIdx* indices;
        const CommandItem* commands;
        const TextureItem* textures;
        int vertexCount;
        int indexCount;
        int commandCount;
        int textureCount;
        float width;
        float height;
        int blocking;
        int mouse;
        int typing;
        int scripts;
    };

    struct KeyInfo {
        int code;
        const char* name;
        ImGuiKey key;
    };

    const KeyInfo NamedKeys[] = {
        {8, "Backspace", ImGuiKey_Backspace}, {9, "Tab", ImGuiKey_Tab}, {13, "Enter", ImGuiKey_Enter}, {27, "Escape", ImGuiKey_Escape},
        {32, "Space", ImGuiKey_Space}, {39, nullptr, ImGuiKey_Apostrophe}, {44, nullptr, ImGuiKey_Comma}, {45, nullptr, ImGuiKey_Minus},
        {46, nullptr, ImGuiKey_Period}, {47, nullptr, ImGuiKey_Slash}, {59, nullptr, ImGuiKey_Semicolon}, {61, nullptr, ImGuiKey_Equal},
        {91, nullptr, ImGuiKey_LeftBracket}, {92, nullptr, ImGuiKey_Backslash}, {93, nullptr, ImGuiKey_RightBracket}, {96, nullptr, ImGuiKey_GraveAccent},
        {127, "Delete", ImGuiKey_Delete}, {266, nullptr, ImGuiKey_KeypadDecimal}, {267, nullptr, ImGuiKey_KeypadDivide}, {268, nullptr, ImGuiKey_KeypadMultiply},
        {269, nullptr, ImGuiKey_KeypadSubtract}, {270, nullptr, ImGuiKey_KeypadAdd}, {271, "Enter", ImGuiKey_KeypadEnter},
        {273, "Up", ImGuiKey_UpArrow}, {274, "Down", ImGuiKey_DownArrow}, {275, "Right", ImGuiKey_RightArrow}, {276, "Left", ImGuiKey_LeftArrow},
        {277, "Insert", ImGuiKey_Insert}, {278, "Home", ImGuiKey_Home}, {279, "End", ImGuiKey_End}, {280, "PageUp", ImGuiKey_PageUp}, {281, "PageDown", ImGuiKey_PageDown},
        {303, "Shift", ImGuiKey_RightShift}, {304, "Shift", ImGuiKey_LeftShift}, {305, "Control", ImGuiKey_RightCtrl}, {306, "Control", ImGuiKey_LeftCtrl},
        {307, "Alt", ImGuiKey_RightAlt}, {308, "Alt", ImGuiKey_LeftAlt},
        {323, "MouseLeft", ImGuiKey_None}, {324, "MouseRight", ImGuiKey_None}, {325, "MouseMiddle", ImGuiKey_None},
    };

    Callbacks game_;
    bool started = false;
    bool shown = false;
    std::unique_ptr<frame::Frame> built;
    std::vector<CommandItem> commands;
    std::vector<textures::Op> ops;
    std::vector<TextureItem> items;
    std::string clipboard;
    bool modifiers[6] = {};

    KeyInfo Find(int code, char* buffer) {
        if (code >= 'a' && code <= 'z') {
            std::snprintf(buffer, 8, "%c", code - 'a' + 'A');
            return {code, buffer, (ImGuiKey)(ImGuiKey_A + code - 'a')};
        }
        if (code >= '0' && code <= '9') {
            std::snprintf(buffer, 8, "%c", code);
            return {code, buffer, (ImGuiKey)(ImGuiKey_0 + code - '0')};
        }
        if (code >= 256 && code <= 265) return {code, nullptr, (ImGuiKey)(ImGuiKey_Keypad0 + code - 256)};
        if (code >= 282 && code <= 296) {
            std::snprintf(buffer, 8, "F%d", code - 281);
            return {code, buffer, (ImGuiKey)(ImGuiKey_F1 + code - 282)};
        }
        for (const KeyInfo& known : NamedKeys)
            if (known.code == code) return known;
        return {code, nullptr, ImGuiKey_None};
    }

    std::string Ask(int word, const std::string& argument, bool& known) {
        std::vector<char> buffer(TextLimit);
        int length = game_.word(word, argument.c_str(), buffer.data(), TextLimit);
        known = length >= 0;
        return known ? std::string(buffer.data(), (size_t)std::min(length, TextLimit)) : std::string();
    }

    void Log(const std::string& line) { game_.log(line.data(), (int)line.size()); }

    bool Send(const std::string& name, const std::string& data) { return game_.send(name.c_str(), data.data(), (int)data.size()) != 0; }

    images::State Want(const std::string& id, fs::path& path) {
        char buffer[PathLimit] = "";
        int state = game_.want(id.c_str(), buffer, PathLimit);
        buffer[PathLimit - 1] = 0;
        path = fs::u8path(buffer);
        return state == 0 ? images::State::Ready : state == 1 ? images::State::Loading : images::State::Failed;
    }

    const char* Paste(ImGuiContext*) {
        bool known = false;
        clipboard = Ask(ClipboardWord, {}, known);
        return clipboard.c_str();
    }

    void Copy(ImGuiContext*, const char* text) { game_.copy(text); }

    void Release() {
        ops.clear();
        items.clear();
        commands.clear();
        built.reset();
    }
}

namespace game {
    bool PlayerPosition(float* value) { return game_.position(PlayerPlace, value) != 0; }

    bool CameraPosition(float* value) { return game_.position(CameraPlace, value) != 0; }

    std::string PlayerName() {
        bool known = false;
        return Ask(PlayerWord, {}, known);
    }

    std::vector<unsigned char> Font(const std::string& file) {
        int size = game_.font(file.c_str(), nullptr, 0);
        if (size <= 0) return {};
        std::vector<unsigned char> data((size_t)size);
        if (game_.font(file.c_str(), data.data(), size) != size) data.clear();
        return data;
    }

    std::vector<Part> Parts(const std::string& element) {
        PartItem found[ElementLimit];
        int count = std::min(game_.parts(element.c_str(), found, ElementLimit), ElementLimit);
        std::vector<Part> parts;
        for (int i = 0; i < count; i++) parts.push_back({found[i].id, found[i].shown != 0, found[i].active != 0});
        return parts;
    }

    void Hide(const std::string& element, std::map<int, Saved>& saved) {
        std::vector<SavedItem> entries;
        for (const auto& entry : saved)
            entries.push_back({entry.first, entry.second.canvas, entry.second.active, {entry.second.scale[0], entry.second.scale[1], entry.second.scale[2]}});
        int known = (int)entries.size();
        entries.resize(entries.size() + ElementLimit);
        int count = std::min(game_.hide(element.c_str(), entries.data(), known, (int)entries.size()), (int)entries.size());
        for (int i = known; i < count; i++) {
            Saved state;
            state.canvas = entries[i].canvas != 0;
            state.active = entries[i].active != 0;
            std::copy(entries[i].scale, entries[i].scale + 3, state.scale);
            saved[entries[i].id] = state;
        }
    }

    void Restore(const std::string& element, const std::map<int, Saved>& saved) {
        std::vector<SavedItem> entries;
        for (const auto& entry : saved)
            entries.push_back({entry.first, entry.second.canvas, entry.second.active, {entry.second.scale[0], entry.second.scale[1], entry.second.scale[2]}});
        game_.restore(element.c_str(), entries.data(), (int)entries.size());
    }

    bool Children(const std::string& element, std::vector<std::string>& names) {
        bool known = false;
        std::string joined = Ask(ChildrenWord, element, known);
        if (!known) return false;
        for (size_t at = 0; at < joined.size();) {
            size_t end = joined.find('\n', at);
            if (end == std::string::npos) end = joined.size();
            names.push_back(joined.substr(at, end - at));
            at = end + 1;
        }
        return true;
    }

    bool CursorLocked() { return game_.cursor(IsLocked, 0) != 0; }

    void FreeCursor() { game_.cursor(::Free, 0); }

    void ReturnCursor(bool wasLocked) { game_.cursor(::Return, wasLocked); }

    void SuppressInput() { game_.suppress(); }
}

EXPORT int scripts_start(const Callbacks* callbacks, const char* local, const char* server) {
    if (started) return 0;
    game_ = *callbacks;
    runtime::SetLogger(Log);
    api::SetSender(Send);
    images::SetSource(Want);
    IMGUI_CHECKVERSION();
    ImGui::CreateContext();
    ImGuiIO& io = ImGui::GetIO();
    io.IniFilename = nullptr;
    io.LogFilename = nullptr;
    io.ConfigFlags |= ImGuiConfigFlags_NoMouseCursorChange;
    io.BackendFlags |= ImGuiBackendFlags_RendererHasVtxOffset | ImGuiBackendFlags_RendererHasTextures;
    io.BackendRendererName = "openkogama-client";
    io.ConfigErrorRecoveryEnableAssert = false;
    io.ConfigErrorRecoveryEnableTooltip = false;
    ImGui::GetPlatformIO().Platform_GetClipboardTextFn = Paste;
    ImGui::GetPlatformIO().Platform_SetClipboardTextFn = Copy;
    api::Style();
    started = true;
    runtime::Open({{fs::u8path(local), ""}, {fs::u8path(server), "server:"}});
    return 1;
}

EXPORT void scripts_key(int code, int down) {
    if (!started) return;
    char buffer[8];
    KeyInfo info = Find(code, buffer);
    ImGuiIO& io = ImGui::GetIO();
    if (code >= 303 && code <= 308) {
        static const ImGuiKey kinds[] = {ImGuiMod_Shift, ImGuiMod_Ctrl, ImGuiMod_Alt};
        int pair = (code - 303) / 2;
        modifiers[code - 303] = down != 0;
        io.AddKeyEvent(kinds[pair], modifiers[pair * 2] || modifiers[pair * 2 + 1]);
    }
    if (code >= 323 && code <= 325) io.AddMouseButtonEvent(code - 323, down != 0);
    else if (info.key != ImGuiKey_None) io.AddKeyEvent(info.key, down != 0);
    if (info.name && !(shown && io.WantTextInput)) api::Key(info.name, down != 0);
}

EXPORT void scripts_pointer(float x, float y, int touch) {
    if (!started) return;
    ImGuiIO& io = ImGui::GetIO();
    io.AddMouseSourceEvent(touch ? ImGuiMouseSource_TouchScreen : ImGuiMouseSource_Mouse);
    io.AddMousePosEvent(x, y);
}

EXPORT void scripts_wheel(float x, float y) {
    if (!started) return;
    ImGui::GetIO().AddMouseWheelEvent(x, y);
    if (y != 0) api::Wheel(y);
}

EXPORT void scripts_write(const char* text) {
    if (started) ImGui::GetIO().AddInputCharactersUTF8(text);
}

EXPORT void scripts_focus(int focused) {
    if (!started) return;
    ImGui::GetIO().AddFocusEvent(focused != 0);
    if (!focused) api::ReleaseKeys();
}

EXPORT int scripts_consumed(int code) {
    if (!started) return 0;
    char buffer[8];
    KeyInfo info = Find(code, buffer);
    return info.name && api::Consumed(info.name);
}

EXPORT void scripts_message(const char* name, const char* data, int length) {
    if (started) runtime::Emit("message", {runtime::Arg::Of(std::string(name)), runtime::Arg::Of(std::string(data, (size_t)length))});
}

EXPORT void scripts_loading() {
    if (started) api::Unblock();
}

EXPORT void scripts_world() {
    if (!started) return;
    runtime::Emit("world");
    runtime::Keep("world");
}

EXPORT void scripts_watch() {
    if (started) runtime::Watch();
}

EXPORT void scripts_late() {
    if (started) api::HoldCursor();
}

EXPORT void scripts_frame(double dt, float width, float height, float scale, Output* output) {
    *output = {};
    if (!started) return;
    runtime::Tick(dt);
    api::Maintain(dt);
    api::HoldCursor();
    if (api::Blocking()) game::SuppressInput();
    images::Sweep();
    Release();
    ImGuiIO& io = ImGui::GetIO();
    if (runtime::Count() > 0 && width > 0 && height > 0) {
        io.DeltaTime = dt > 0 ? (float)dt : 1.0f / 60.0f;
        io.DisplaySize = ImVec2(width, height);
        io.DisplayFramebufferScale = ImVec2(scale, scale);
        api::LoadFonts();
        ImGui::NewFrame();
        runtime::Draw();
        ImGui::Render();
        built = frame::Build(ImGui::GetDrawData());
        for (const frame::Command& command : built->commands) {
            for (unsigned i = command.first; i < command.first + command.count; i++) built->indices[i] += command.base;
            commands.push_back({{command.clip.x, command.clip.y, command.clip.z, command.clip.w}, (uint64_t)command.texture, (int)command.first, (int)command.count, command.nearest, 0});
        }
        shown = true;
        output->vertices = built->vertices.data();
        output->indices = built->indices.data();
        output->commands = commands.data();
        output->vertexCount = (int)built->vertices.size();
        output->indexCount = (int)built->indices.size();
        output->commandCount = (int)commands.size();
        output->width = width;
        output->height = height;
        output->mouse = io.WantCaptureMouse;
        output->typing = io.WantTextInput;
    }
    else shown = false;
    ops = textures::Take();
    for (const textures::Op& op : ops) items.push_back({op.id, op.pixels.data(), (int)op.kind, op.x, op.y, op.width, op.height, 0});
    output->textures = items.data();
    output->textureCount = (int)items.size();
    output->blocking = api::Blocking();
    output->scripts = runtime::Count();
}

EXPORT void scripts_stop() {
    if (!started) return;
    runtime::Close();
    Release();
    ImGui::DestroyContext();
    started = false;
    shown = false;
}
