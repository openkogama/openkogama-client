using System;

public static class TextCommand
{
    private class Command
    {
        private string[] commandComponents;

        public string Name { get => default; }
        public int ArgCount { get => default; }

        private Command(string[] commandComponents) { }

        public string Arg(int i) { return default; }
        public static implicit operator Command(string commandLine) { return default; }
    }

    public static void Resolve(string commandLine) { }
    private static void Command_AssetBundleCacheTest(Command command) { }
    private static void Command_Invalid(Command command) { }
    public static void NotifyUser(string msg) { }
}
