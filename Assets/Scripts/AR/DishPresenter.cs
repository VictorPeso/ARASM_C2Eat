using UnityEngine;
using Vuforia;

namespace C2Eat.AR
{
    /// <summary>
    /// Shows one dish model at a time on the anchor under the Image Target,
    /// replacing the previous one. Showing and hiding on tracking changes is done by
    /// Vuforia's DefaultObserverEventHandler on the target; this class only makes sure a model
    /// created while the marker is not tracked starts hidden.
    /// </summary>
    public sealed class DishPresenter : MonoBehaviour
    {
        [SerializeField] private ObserverBehaviour imageTarget;
        [SerializeField] private Transform dishAnchor;

        private GameObject currentModel;

        public void Show(GameObject modelPrefab)
        {
            Clear();
            currentModel = Instantiate(modelPrefab, dishAnchor, false);
            SetVisible(currentModel, IsTargetTracked());
        }

        public void Clear()
        {
            if (currentModel != null)
                Destroy(currentModel);
            currentModel = null;
        }

        private bool IsTargetTracked()
        {
            Status status = imageTarget.TargetStatus.Status;
            return status == Status.TRACKED || status == Status.EXTENDED_TRACKED;
        }

        private static void SetVisible(GameObject model, bool visible)
        {
            foreach (Renderer modelRenderer in model.GetComponentsInChildren<Renderer>(true))
                modelRenderer.enabled = visible;
        }
    }
}
