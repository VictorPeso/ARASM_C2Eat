namespace C2Eat.UI
{
    /// <summary>
    /// Decides which status hint the AR screen shows, most important first:
    /// camera starting, marker not in view (once a dish is chosen), model loading.
    /// </summary>
    public static class ARStatus
    {
        /// <param name="text">Hint to show, or null for none.</param>
        /// <param name="busy">True when something is in progress (shows a spinner).</param>
        public static void For(bool cameraRunning, bool dishSelected, bool markerTracked, bool modelLoading,
            out string text, out bool busy)
        {
            if (!cameraRunning)
            {
                text = UiText.StartingCamera;
                busy = true;
            }
            else if (dishSelected && !markerTracked)
            {
                text = UiText.PointAtMarker;
                busy = false;
            }
            else if (modelLoading)
            {
                text = UiText.LoadingModel;
                busy = true;
            }
            else
            {
                text = null;
                busy = false;
            }
        }
    }
}
