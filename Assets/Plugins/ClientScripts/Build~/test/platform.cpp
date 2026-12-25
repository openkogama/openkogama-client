#include "platform.h"
#include <fstream>
#include <iterator>

namespace platform {
    std::vector<unsigned char> Font(const std::string&) {
        std::ifstream file(FONT, std::ios::binary);
        return {std::istreambuf_iterator<char>(file), std::istreambuf_iterator<char>()};
    }

    void Browse(const std::string&) {}
    bool Release(const char*) { return false; }
    int Sound(Voice, int, const void*, const float*, int, int, int, float, float, bool) { return 0; }
    std::u16string Media(const std::filesystem::path&) { return {}; }
    void* Symbol(const char*) { return nullptr; }
}
