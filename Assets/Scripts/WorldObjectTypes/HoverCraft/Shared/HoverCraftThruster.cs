using System;
using UnityEngine;

namespace WorldObjectTypes.HoverCraft.Shared
{
    public class HoverCraftThruster : MonoBehaviour
    {
        [SerializeField]
        private ParticleSystem thrusterParticleSystem;
        [SerializeField]
        private GameObject thrusterMesh;

        public HoverCraftThruster() { }

        public void UpdateSize(float thrustersSize)
        {
            ParticleSystem.SizeOverLifetimeModule sizeOverLifetime = thrusterParticleSystem.sizeOverLifetime;
            AnimationCurve animationCurve = new AnimationCurve();
            animationCurve.AddKey(0f, 1f);
            animationCurve.AddKey(thrustersSize, 0f);
            sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, animationCurve);
        }

        public void UpdateColor(Gradient thrustersColor)
        {
            ParticleSystem.ColorOverLifetimeModule colorOverLifetime = thrusterParticleSystem.colorOverLifetime;
            colorOverLifetime.color = new ParticleSystem.MinMaxGradient(thrustersColor);
        }

        public void ToggleOnOff(bool useThrusters)
        {
            ParticleSystem.EmissionModule emission = thrusterParticleSystem.emission;
            emission.enabled = useThrusters;
            thrusterParticleSystem.gameObject.SetActive(useThrusters);
            thrusterMesh.SetActive(useThrusters);
        }

        public void Disable()
        {
            ParticleSystem.EmissionModule emission = thrusterParticleSystem.emission;
            emission.enabled = false;
            thrusterParticleSystem.Clear();
            thrusterParticleSystem.gameObject.SetActive(false);
        }
    }
}
