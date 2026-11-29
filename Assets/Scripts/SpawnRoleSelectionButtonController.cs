using System;
using MV.Common;
using UnityEngine;
using UnityEngine.UI;

public class SpawnRoleSelectionButtonController : MonoBehaviour
{
    [SerializeField]
    private GameObject selectButton;
    [SerializeField]
    private GameObject buyTierButton;
    [SerializeField]
    private GameObject lockedTierButton;
    [SerializeField]
    private UnityEngine.UI.Text buyTierButtonText;
    [SerializeField]
    private UnityEngine.UI.Text lockedTierButtonText;
    [SerializeField]
    private GameObject FreeTryUI;
    private GamePassTier currentSpawnRoleGamePassTier;

    public SpawnRoleSelectionButtonController() { }

    public void OnNewSelectedSpawnRole(GamePassTier spawnRoleTier) { }
    private void OnEnable() { }
}
