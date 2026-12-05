using System;

public class QuitIdle : QuitBaseCallback
{
    public QuitIdle() { }

    public void OnQuit()
    {
        BrowserCommGotoRequests.GotoIdle();
    }
}
