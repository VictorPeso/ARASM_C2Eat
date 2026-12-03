using UnityEngine;
using Vuforia;

namespace C2Eat.AR
{
    /// <summary>
    /// Initializes Vuforia (and therefore the camera) only when the AR scene is opened.
    /// Requires "Delayed Initialization" to be enabled in the Vuforia Configuration.
    /// </summary>
    public sealed class VuforiaStarter : MonoBehaviour
    {
        private void Awake()
        {
            if (!VuforiaApplication.Instance.IsInitialized)
                VuforiaApplication.Instance.Initialize();
        }
    }
}
