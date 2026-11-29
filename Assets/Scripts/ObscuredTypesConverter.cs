using System;

public static class ObscuredTypesConverter
{
    public static object CreateObscuredValue(object value) { return default; }
    public static object CreateUnObscuredValue(object obscuredValue) { return default; }
}
