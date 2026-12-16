using System;
using UnityEngine;

namespace RTG
{
    public class ColorTransition
    {
        private ColorRef _colorRef;
        private Color _fadeInColor;
        private Color _fadeOutColor;
        private State _state;
        private float _durationInSeconds;
        private float _elapsedTimeInSeconds;
        private bool _isActive;

        public State TransitionState => _state;

        public Color FadeInColor
        {
            get
            {
                return _fadeInColor;
            }
            set
            {
                _fadeInColor = value;
            }
        }

        public Color FadeOutColor
        {
            get
            {
                return _fadeOutColor;
            }
            set
            {
                _fadeOutColor = value;
            }
        }

        public float DurationInSeconds { get => default; set { } }
        public bool IsActive => _isActive;

        public event ColorTransitionBeginHandler TransitionBegin;
        public event ColorTransitionEndHandler TransitionEnd;

        public enum State
        {
            CompleteFadeIn = 0,
            CompleteFadeOut = 1,
            FadingIn = 2,
            FadingOut = 3,
            Ready = 4
        }

        public delegate void ColorTransitionBeginHandler(ColorTransition colorTransition);

        public delegate void ColorTransitionEndHandler(ColorTransition colorTransition);

        public ColorTransition(ColorRef colorRef) { }

        public void BeginFadeIn(bool startFromCurrentColor) { }
        public void BeginFadeOut(bool startFromCurrentColor) { }
        public void Update(float elapsedTime) { }
        private void End() { }
    }
}
