#include "game.h"
#include <fstream>
#include <iterator>

namespace game {
    bool PlayerPosition(float*) { return false; }
    bool CameraPosition(float*) { return false; }
    std::string PlayerName() { return {}; }
    std::vector<unsigned char> Font(const std::string&) {
        std::ifstream file(FONT, std::ios::binary);
        return {std::istreambuf_iterator<char>(file), std::istreambuf_iterator<char>()};
    }
    std::vector<Part> Parts(const std::string&) { return {}; }
    void Hide(const std::string&, std::map<int, Saved>&) {}
    void Restore(const std::string&, const std::map<int, Saved>&) {}
    bool Children(const std::string&, std::vector<std::string>&) { return false; }
    bool CursorLocked() { return false; }
    void FreeCursor() {}
    void ReturnCursor(bool) {}
    void SuppressInput() {}
}
