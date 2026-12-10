using System;
using UnityEngine;
using Vuforia;

namespace C2Eat.AR
{
    /// <summary>
    /// Reports whether the Vuforia camera is running and whether the menu marker is tracked,
    /// so the HUD can tell the user what to do.
    /// </summary>
    public sealed class ARTrackingMonitor : MonoBehaviour
    {
        [SerializeField] private ObserverBehaviour imageTarget;

        public bool IsCameraRunning { get; private set; }
        public bool IsMarkerTracked { get; private set; }

        /// <summary>Raised when either value changes.</summary>
        public event Action Changed;

        private void OnEnable()
        {
            VuforiaApplication.Instance.OnVuforiaStarted += OnVuforiaStarted;
            VuforiaApplication.Instance.OnVuforiaStopped += OnVuforiaStopped;
            imageTarget.OnTargetStatusChanged += OnTargetStatusChanged;

            IsCameraRunning = VuforiaApplication.Instance.IsRunning;
            IsMarkerTracked = IsTracked(imageTarget.TargetStatus);
        }

        private void OnDisable()
        {
            VuforiaApplication.Instance.OnVuforiaStarted -= OnVuforiaStarted;
            VuforiaApplication.Instance.OnVuforiaStopped -= OnVuforiaStopped;
            if (imageTarget != null)
                imageTarget.OnTargetStatusChanged -= OnTargetStatusChanged;
        }

        private void OnVuforiaStarted() => SetCameraRunning(true);

        private void OnVuforiaStopped() => SetCameraRunning(false);

        private void SetCameraRunning(bool running)
        {
            if (IsCameraRunning == running)
                return;
            IsCameraRunning = running;
            Changed?.Invoke();
        }

        private void OnTargetStatusChanged(ObserverBehaviour observer, TargetStatus status)
        {
            bool tracked = IsTracked(status);
            if (IsMarkerTracked == tracked)
                return;
            IsMarkerTracked = tracked;
            Changed?.Invoke();
        }

        /// <summary>Same rule as Vuforia's DefaultObserverEventHandler, which shows the dish models.</summary>
        private static bool IsTracked(TargetStatus status) =>
            status.Status == Status.TRACKED || status.Status == Status.EXTENDED_TRACKED;
    }
}
