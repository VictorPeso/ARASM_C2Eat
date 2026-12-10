using C2Eat.Services;

namespace C2Eat.Bootstrap
{
    /// <summary>
    /// File picker for the current platform. The demo runs in the Unity Editor, which has a native
    /// file dialog; other platforms (e.g. a future Android build) need their own picker.
    /// </summary>
    public sealed class PlatformModelFilePicker : IModelFilePicker
    {
#if UNITY_EDITOR
        public bool IsAvailable => true;

        public string PickGlbFile(string title)
        {
            string path = UnityEditor.EditorUtility.OpenFilePanel(title, "", "glb");
            return string.IsNullOrEmpty(path) ? null : path;
        }
#else
        public bool IsAvailable => false;

        public string PickGlbFile(string title) => null;
#endif
    }
}
