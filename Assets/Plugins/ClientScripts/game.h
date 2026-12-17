#pragma once
#include <map>
#include <string>
#include <vector>

namespace game {
    bool PlayerPosition(float* value);
    std::string PlayerName();
    std::vector<unsigned char> Font(const std::string& file);
    bool CameraPosition(float* value);

    struct Part {
        int id;
        bool shown;
        bool active;
    };

    struct Saved {
        bool canvas = false;
        bool active = true;
        float scale[3] = {1, 1, 1};
    };

    std::vector<Part> Parts(const std::string& element);
    void Hide(const std::string& element, std::map<int, Saved>& saved);
    void Restore(const std::string& element, const std::map<int, Saved>& saved);
    bool Children(const std::string& element, std::vector<std::string>& names);
    bool CursorLocked();
    void FreeCursor();
    void ReturnCursor(bool wasLocked);
    void SuppressInput();
}
