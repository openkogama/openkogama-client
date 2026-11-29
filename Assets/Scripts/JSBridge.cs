using System;

public static class JSBridge
{
    private static void DoKGMEval(string str) { }
    public static void ExternalEval(string script) { }
    public static void ExternalCall(string functionName, params object[] args) { }
    private static string BuildInvocationForArguments(string functionName, params object[] args) { return default; }
    private static string ObjectToJSString(object o) { return default; }
}
