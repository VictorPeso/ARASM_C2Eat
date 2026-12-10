using UnityEngine;

namespace C2Eat.AR
{
    /// <summary>
    /// Spinning ring shown on the marker while an uploaded model loads. Turns to face the camera.
    /// </summary>
    public sealed class LoadingIndicator : MonoBehaviour
    {
        [SerializeField] private Transform ring;
        [SerializeField] private float degreesPerSecond = 270f;

        private void LateUpdate()
        {
            Camera viewCamera = Camera.main;
            if (viewCamera != null)
                transform.rotation = Quaternion.LookRotation(transform.position - viewCamera.transform.position, viewCamera.transform.up);

            ring.Rotate(0f, 0f, degreesPerSecond * Time.deltaTime, Space.Self);
        }
    }
}
