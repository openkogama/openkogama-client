using System;
using UnityEngine;

namespace IngameController.MVEditor
{
    public class TransformGizmo : MonoBehaviour
    {
        [SerializeField]
        private LineRenderer lineRendererX;
        [SerializeField]
        private LineRenderer lineRendererY;
        [SerializeField]
        private LineRenderer lineRendererZ;

        public TransformGizmo() { }

        public void Activate()
        {
            gameObject.SetActive(true);
        }

        public void Deactivate()
        {
            gameObject.SetActive(false);
        }
    }
}
