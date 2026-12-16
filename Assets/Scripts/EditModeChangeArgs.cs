using System;

public struct EditModeChangeArgs
{
    public bool playInEditor;

    public EditModeChangeArgs(bool state)
    {
        playInEditor = state;
    }
}
