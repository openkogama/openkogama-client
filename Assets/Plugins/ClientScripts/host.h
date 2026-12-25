#pragma once
#include "okmod.h"

namespace host {
    const OkMod* Api();
    int Event(const char* name, int64_t* args, int count, int64_t* result);
    bool Flag(const char* name, double& value);
    void Clear();
    void Fresh();
}
