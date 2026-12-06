using System;
using UnityEngine;

public class MVUtils : MonoBehaviour
{
    public MVUtils() { }

    private static bool CheckPro()
    {
        if (!MVGameControllerBase.WebPlayAsTouch)
        {
            System.Diagnostics.Process[] processes = System.Diagnostics.Process.GetProcesses();
            foreach (System.Diagnostics.Process process in processes)
            {
                if (!process.HasExited)
                {
                    if (process.ProcessName.ToLower().Contains("cheat") && process.ProcessName.ToLower().Contains("engine"))
                    {
                        return false;
                    }
                    if (process.ProcessName.ToLower().Contains("Elysiox"))
                    {
                        return false;
                    }
                }
            }
        }
        return true;
    }
}
