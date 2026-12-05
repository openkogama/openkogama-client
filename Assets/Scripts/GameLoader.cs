using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameLoader : MonoBehaviour
{
    private static bool applicationStartUp = true;

    public GameLoader() { }
    static GameLoader() { }

    public static void UnloadGame()
    {
        SceneManager.LoadScene(0, LoadSceneMode.Single);
        applicationStartUp = false;
    }

    protected void Awake()
    {
        if (!applicationStartUp)
        {
            Cleanup();
        }
    }

    protected void Start()
    {
        if (!applicationStartUp)
        {
            Resources.UnloadUnusedAssets();
            GC.Collect();
            CloseGame();
        }
    }

    private void Cleanup()
    {
        CullingApiWrapper.PostDestroyCleanup();
        MVGameControllerBase.PostDestroyCleanup();
        AsyncWWWManager.PostResetCleanup();
        TimedPlayReward.RewardTracker.PostResetCleanup();
        BackButtonManager.PostDestroyCleanup();
        GamePointGainEffectManager.PostResetCleanup();
    }

    private void CloseGame()
    {
    }
}
