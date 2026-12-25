#include "host.h"
#include "il2cpp.h"
#include "runtime.h"
#include <map>
#include <string>
#include <vector>

struct ok_call {
    int64_t* args;
    int count;
    int64_t result;
    bool cancelled;
};

namespace host {
    namespace {
        struct Handler {
            std::string event;
            ok_handler run;
            void* user;
        };

        std::vector<Handler> handlers;
        std::map<std::string, int> flags;
        std::map<std::string, double> params;

        void Log(ok_log_level, const char* message) { runtime::Log(message); }

        ok_sub On(const char* event, ok_handler run, void* user) {
            handlers.push_back({event, run, user});
            return handlers.size();
        }

        int64_t ArgInt(ok_call* call, int index) { return index >= 0 && index < call->count ? call->args[index] : 0; }
        ok_object ArgObject(ok_call* call, int index) { return (ok_object)ArgInt(call, index); }

        void SetArg(ok_call* call, int index, int64_t value) {
            if (index >= 0 && index < call->count) call->args[index] = value;
        }

        void SetResult(ok_call* call, int64_t value) { call->result = value; }
        void Cancel(ok_call* call) { call->cancelled = true; }
        void SetFlag(const char* name, int on) { flags[name] = on; }

        int GetFlag(const char* name) {
            auto found = flags.find(name);
            return found == flags.end() ? 0 : found->second;
        }

        void SetParam(const char* name, double value) { params[name] = value; }

        double GetParam(const char* name, double fallback) {
            auto found = params.find(name);
            return found == params.end() ? fallback : found->second;
        }

        OkMod Build() {
            OkMod api{};
            api.abi = OKMOD_ABI;
            api.size = sizeof(OkMod);
            api.log = Log;
            api.on = On;
            api.arg_int = ArgInt;
            api.arg_object = ArgObject;
            api.set_arg_int = SetArg;
            api.set_result_int = SetResult;
            api.cancel = Cancel;
            api.flag_set = SetFlag;
            api.flag_get = GetFlag;
            api.param_set_num = SetParam;
            api.param_get_num = GetParam;
            il2cpp::Fill(api);
            return api;
        }
    }

    const OkMod* Api() {
        static const OkMod api = Build();
        return il2cpp::Ready() ? &api : nullptr;
    }

    int Event(const char* name, int64_t* args, int count, int64_t* result) {
        ok_call call{args, count, result ? *result : 0, false};
        for (const Handler& handler : handlers)
            if (handler.event == name) handler.run(&call, handler.user);
        if (result) *result = call.result;
        return call.cancelled;
    }

    bool Flag(const char* name, double& value) {
        if (!GetFlag(name)) return false;
        value = GetParam((std::string(name) + "_value").c_str(), GetParam((std::string(name) + "_size").c_str(), 0));
        return true;
    }

    void Clear() {
        handlers.clear();
        flags.clear();
        params.clear();
    }

    void Fresh() { il2cpp::Fresh(); }
}
