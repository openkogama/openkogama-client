using System;
using System.Collections;
using System.Collections.Generic;
using MV.Common;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelLoader : MonoBehaviour
{
    private const string SceneDesktopPlayMode = "DesktopPlayModeGUI";
    private const string SceneTouchPlayMode = "AndroidPlayModeGUI";
    private const string SceneTouchEditMode = "AndroidEditModeGUI";
    private const string SceneDesktopEditMode = "DesktopEditModeGUI";
    private const string SceneDesktopAvatarEditMode = "DesktopAvatarEditModeGUI";
    private static Dictionary<ScenesForMode, string[]> scenesForModeMap = new Dictionary<ScenesForMode, string[]>
    {
        {
            ScenesForMode.PlayMode,
            new string[1] { "DesktopPlayModeGUI" }
        },
        {
            ScenesForMode.PlayModeTourist,
            new string[1] { "DesktopPlayModeGUI" }
        },
        {
            ScenesForMode.EditMode,
            new string[2] { "DesktopEditModeGUI", "DesktopPlayModeGUI" }
        },
        {
            ScenesForMode.AvatarEditMode,
            new string[1] { "DesktopAvatarEditModeGUI" }
        }
    };
    private List<AsyncOperation> pendingScenes = new List<AsyncOperation>();
    private Action callback;

    public LevelLoader() { }
    static LevelLoader() { }

    public void LoadScenes(MVGameMode gameMode, bool tourist, bool useTouch, Action callback)
    {
        switch (gameMode)
        {
        case MVGameMode.Play:
        case MVGameMode.SpacePlay:
            LoadScenes(tourist ? ScenesForMode.PlayModeTourist : ScenesForMode.PlayMode, callback);
            break;
        case MVGameMode.Edit:
        case MVGameMode.SpaceEdit:
            LoadScenes(ScenesForMode.EditMode, callback);
            break;
        case MVGameMode.CharacterEditor:
            LoadScenes(ScenesForMode.AvatarEditMode, callback);
            break;
        }
    }

    private void LoadScenes(ScenesForMode mode, Action callback)
    {
        this.callback = callback;
        string[] array = scenesForModeMap[mode];
        for (int i = 0; i < array.Length; i++)
        {
            pendingScenes.Add(SceneManager.LoadSceneAsync(array[i], LoadSceneMode.Additive));
        }
        StartCoroutine(WaitForLoadingScenesCoroutine());
    }

    private IEnumerator WaitForLoadingScenesCoroutine()
    {
        while (true)
        {
            for (int num = pendingScenes.Count - 1; num >= 0; num--)
            {
                if (pendingScenes[num].isDone)
                {
                    pendingScenes.RemoveAt(num);
                }
            }
            if (pendingScenes.Count < 1)
            {
                break;
            }
            yield return null;
        }
        if (callback != null)
        {
            callback();
        }
    }
}
