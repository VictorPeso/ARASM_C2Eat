namespace C2Eat.Services
{
    /// <summary>
    /// Lets the owner choose a .glb file on this device.
    /// </summary>
    public interface IModelFilePicker
    {
        /// <summary>False where no picker exists yet (today: outside the Unity Editor).</summary>
        bool IsAvailable { get; }

        /// <summary>Opens the picker; returns the chosen file path, or null if cancelled.</summary>
        string PickGlbFile(string title);
    }
}
