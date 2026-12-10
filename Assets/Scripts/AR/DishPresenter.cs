using System;
using System.Threading.Tasks;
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
        [Tooltip("Shown on the marker while a model loads.")]
        [SerializeField] private GameObject loadingIndicator;

        private DishModelFactory factory;
        private GameObject currentModel;
        private int requestVersion;

        public bool IsLoading { get; private set; }

        /// <summary>Raised when <see cref="IsLoading"/> changes.</summary>
        public event Action LoadingChanged;

        public void Initialize(DishModelFactory modelFactory)
        {
            factory = modelFactory ?? throw new ArgumentNullException(nameof(modelFactory));
        }

        /// <returns>True if the dish's model is now shown; false if there was none, or another dish was chosen meanwhile.</returns>
        public async Task<bool> ShowAsync(Dish dish)
        {
            Clear();
            int version = requestVersion;

            GameObject model;
            SetLoading(true);
            try
            {
                model = await factory.CreateAsync(dish, dishAnchor);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                if (version == requestVersion && this != null)
                    SetLoading(false);
                return false;
            }

            if (version == requestVersion && this != null)
                SetLoading(false); // a newer request keeps its own loading state

            if (model == null)
                return false;
            if (version != requestVersion || this == null) // another dish was chosen, or the scene was left
            {
                Destroy(model);
                return false;
            }

            currentModel = model;
            SetVisible(currentModel, IsTargetTracked());
            return true;
        }

        /// <summary>Rescales the current model if it is an uploaded one (placeholders keep their size).</summary>
        public void SetUploadedModelScale(float scale)
        {
            if (currentModel != null && currentModel.GetComponent<GltfImportOwner>() != null)
                currentModel.transform.localScale = Vector3.one * scale;
        }

        public void Clear()
        {
            requestVersion++;
            if (currentModel != null)
                Destroy(currentModel);
            currentModel = null;
            SetLoading(false);
        }

        private void SetLoading(bool loading)
        {
            if (loadingIndicator != null)
                loadingIndicator.SetActive(loading);
            if (IsLoading == loading)
                return;
            IsLoading = loading;
            LoadingChanged?.Invoke();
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
