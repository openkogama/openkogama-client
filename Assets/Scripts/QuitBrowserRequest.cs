using System;

public class QuitBrowserRequest : QuitBaseCallback
{
    private readonly string url;

    public QuitBrowserRequest(string url) { }

    public void OnQuit() { }
}
