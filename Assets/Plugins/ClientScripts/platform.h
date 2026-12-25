#pragma once
#include <filesystem>
#include <string>
#include <vector>

namespace platform {
    enum class Voice { Start, Set, Stop, Playing, Forget };

    std::vector<unsigned char> Font(const std::string& file);
    void Browse(const std::string& url);
    bool Release(const char* key);
    int Sound(Voice action, int voice, const void* clip, const float* samples, int count, int channels, int rate, float volume, float pitch, bool loop);
    std::u16string Media(const std::filesystem::path& file);
    void* Symbol(const char* name);
}
