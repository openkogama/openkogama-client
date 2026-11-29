using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BoostImageController : MonoBehaviour
{
    [SerializeField]
    private List<BoosterImageDef> boosterImages;

    [Serializable]
    private struct BoosterImageDef
    {
        public BoostType type;
        public Image image;
    }

    public BoostImageController() { }

    public Image GetBoostVisualization(BoostType type) { return default; }
}
