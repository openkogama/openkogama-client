#include "platform.h"
#include <cstddef>
#include <cstdint>
#include <cstring>

#if defined(_WIN32)
#include <windows.h>

void* platform::Symbol(const char* name) {
    HMODULE game = GetModuleHandleW(L"GameAssembly.dll");
    return game ? reinterpret_cast<void*>(GetProcAddress(game, name)) : nullptr;
}

#elif defined(__EMSCRIPTEN__) || defined(__APPLE__)

extern "C" {
    void *il2cpp_domain_get();
    void **il2cpp_domain_get_assemblies(void *, size_t *);
    void *il2cpp_assembly_get_image(void *);
    void *il2cpp_class_from_name(void *, const char *, const char *);
    void *il2cpp_class_get_method_from_name(void *, const char *, int);
    void *il2cpp_runtime_invoke(void *, void *, void **, void **);
    void *il2cpp_object_unbox(void *);
    void *il2cpp_thread_attach(void *);
    void *il2cpp_class_get_field_from_name(void *, const char *);
    size_t il2cpp_field_get_offset(void *);
    int il2cpp_field_get_flags(void *);
    const void *il2cpp_field_get_type(void *);
    int il2cpp_type_get_type(const void *);
    void il2cpp_field_static_get_value(void *, void *);
    void il2cpp_field_static_set_value(void *, void *);
    void *il2cpp_object_get_class(void *);
    bool il2cpp_class_is_assignable_from(void *, void *);
    void *il2cpp_class_get_methods(void *, void **);
    const char *il2cpp_method_get_name(void *);
    uint32_t il2cpp_method_get_param_count(void *);
    const void *il2cpp_method_get_param(void *, uint32_t);
    void *il2cpp_class_from_type(const void *);
    bool il2cpp_class_is_enum(void *);
    void *il2cpp_class_get_parent(void *);
    const void *il2cpp_class_enum_basetype(void *);
    void *il2cpp_object_get_virtual_method(void *, void *);
    void *il2cpp_string_new(const char *);
    int32_t il2cpp_class_value_size(void *, uint32_t *);
    bool il2cpp_class_is_valuetype(const void *);
    void *il2cpp_array_new(void *, uintptr_t);
    uint32_t il2cpp_array_length(void *);
    const uint16_t *il2cpp_string_chars(void *);
    int32_t il2cpp_string_length(void *);
    void *il2cpp_class_get_fields(void *, void **);
    const char *il2cpp_field_get_name(void *);
    bool il2cpp_type_is_byref(const void *);
    bool il2cpp_method_is_generic(const void *);
    void *il2cpp_object_new(void *);
    int il2cpp_array_element_size(const void *);
    void *il2cpp_class_get_element_class(void *);
    void *il2cpp_resolve_icall(const char *);
    uintptr_t il2cpp_gchandle_new(void *, bool);
    void il2cpp_gchandle_free(uintptr_t);
}

void* platform::Symbol(const char* name) {
    static const struct {
        const char* name;
        void* address;
    } known[] = {
        {"il2cpp_domain_get", reinterpret_cast<void*>(il2cpp_domain_get)},
        {"il2cpp_domain_get_assemblies", reinterpret_cast<void*>(il2cpp_domain_get_assemblies)},
        {"il2cpp_assembly_get_image", reinterpret_cast<void*>(il2cpp_assembly_get_image)},
        {"il2cpp_class_from_name", reinterpret_cast<void*>(il2cpp_class_from_name)},
        {"il2cpp_class_get_method_from_name", reinterpret_cast<void*>(il2cpp_class_get_method_from_name)},
        {"il2cpp_runtime_invoke", reinterpret_cast<void*>(il2cpp_runtime_invoke)},
        {"il2cpp_object_unbox", reinterpret_cast<void*>(il2cpp_object_unbox)},
        {"il2cpp_thread_attach", reinterpret_cast<void*>(il2cpp_thread_attach)},
        {"il2cpp_class_get_field_from_name", reinterpret_cast<void*>(il2cpp_class_get_field_from_name)},
        {"il2cpp_field_get_offset", reinterpret_cast<void*>(il2cpp_field_get_offset)},
        {"il2cpp_field_get_flags", reinterpret_cast<void*>(il2cpp_field_get_flags)},
        {"il2cpp_field_get_type", reinterpret_cast<void*>(il2cpp_field_get_type)},
        {"il2cpp_type_get_type", reinterpret_cast<void*>(il2cpp_type_get_type)},
        {"il2cpp_field_static_get_value", reinterpret_cast<void*>(il2cpp_field_static_get_value)},
        {"il2cpp_field_static_set_value", reinterpret_cast<void*>(il2cpp_field_static_set_value)},
        {"il2cpp_object_get_class", reinterpret_cast<void*>(il2cpp_object_get_class)},
        {"il2cpp_class_is_assignable_from", reinterpret_cast<void*>(il2cpp_class_is_assignable_from)},
        {"il2cpp_class_get_methods", reinterpret_cast<void*>(il2cpp_class_get_methods)},
        {"il2cpp_method_get_name", reinterpret_cast<void*>(il2cpp_method_get_name)},
        {"il2cpp_method_get_param_count", reinterpret_cast<void*>(il2cpp_method_get_param_count)},
        {"il2cpp_method_get_param", reinterpret_cast<void*>(il2cpp_method_get_param)},
        {"il2cpp_class_from_type", reinterpret_cast<void*>(il2cpp_class_from_type)},
        {"il2cpp_class_is_enum", reinterpret_cast<void*>(il2cpp_class_is_enum)},
        {"il2cpp_class_get_parent", reinterpret_cast<void*>(il2cpp_class_get_parent)},
        {"il2cpp_class_enum_basetype", reinterpret_cast<void*>(il2cpp_class_enum_basetype)},
        {"il2cpp_object_get_virtual_method", reinterpret_cast<void*>(il2cpp_object_get_virtual_method)},
        {"il2cpp_string_new", reinterpret_cast<void*>(il2cpp_string_new)},
        {"il2cpp_class_value_size", reinterpret_cast<void*>(il2cpp_class_value_size)},
        {"il2cpp_class_is_valuetype", reinterpret_cast<void*>(il2cpp_class_is_valuetype)},
        {"il2cpp_array_new", reinterpret_cast<void*>(il2cpp_array_new)},
        {"il2cpp_array_length", reinterpret_cast<void*>(il2cpp_array_length)},
        {"il2cpp_string_chars", reinterpret_cast<void*>(il2cpp_string_chars)},
        {"il2cpp_string_length", reinterpret_cast<void*>(il2cpp_string_length)},
        {"il2cpp_class_get_fields", reinterpret_cast<void*>(il2cpp_class_get_fields)},
        {"il2cpp_field_get_name", reinterpret_cast<void*>(il2cpp_field_get_name)},
        {"il2cpp_type_is_byref", reinterpret_cast<void*>(il2cpp_type_is_byref)},
        {"il2cpp_method_is_generic", reinterpret_cast<void*>(il2cpp_method_is_generic)},
        {"il2cpp_object_new", reinterpret_cast<void*>(il2cpp_object_new)},
        {"il2cpp_array_element_size", reinterpret_cast<void*>(il2cpp_array_element_size)},
        {"il2cpp_class_get_element_class", reinterpret_cast<void*>(il2cpp_class_get_element_class)},
        {"il2cpp_resolve_icall", reinterpret_cast<void*>(il2cpp_resolve_icall)},
        {"il2cpp_gchandle_new", reinterpret_cast<void*>(il2cpp_gchandle_new)},
        {"il2cpp_gchandle_free", reinterpret_cast<void*>(il2cpp_gchandle_free)},
    };
    for (const auto& symbol : known)
        if (std::strcmp(symbol.name, name) == 0) return symbol.address;
    return nullptr;
}

#else
#include <dlfcn.h>

void* platform::Symbol(const char* name) {
    static void* game = dlopen("libil2cpp.so", RTLD_LAZY);
    return game ? dlsym(game, name) : nullptr;
}

#endif
