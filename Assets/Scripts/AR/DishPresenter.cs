using System;
using C2Eat.Domain;
using UnityEngine;
using Vuforia;

namespace C2Eat.AR
{
    /// <summary>
    /// Shows one dish model at a time on the anchor under the Image Target, replacing the previous one.
    /// Models may load asynchronously (uploaded GLB files); a model that finishes loading after another
    /// dish was chosen is discarded. Showing and hiding on tracking changes is done by Vuforia's
    /// DefaultObserverEventHandler on the target; this class only makes sure a new model starts hidden
    /// while the marker is not tracked.
    /// </summary>
    public sealed class DishPresenter : MonoBehaviour
    {
        [SerializeField] private ObserverBehaviour imageTarget;
        [SerializeField] private Transform dishAnchor;

        private DishModelFactory factory;
        private GameObject currentModel;
        private int requestVersion;

        public void Initialize(DishModelFactory modelFactory)
        {
            factory = modelFactory ?? throw new ArgumentNullException(nameof(modelFactory));
        }

        public async void Show(Dish dish)
        {
            Clear();
            int version = requestVersion;

            GameObject model;
            try
            {
                model = await factory.CreateAsync(dish, dishAnchor);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                return;
            }

            if (model == null)
                return;
            if (version != requestVersion || this == null) // another dish was chosen, or the scene was left
            {
                Destroy(model);
                return;
            }

            currentModel = model;
            SetVisible(currentModel, IsTargetTracked());
        }

        public void Clear()
        {
            requestVersion++;
            if (currentModel != null)
                Destroy(currentModel);
            currentModel = null;
        }

        private void OnDestroy() => requestVersion++;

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
