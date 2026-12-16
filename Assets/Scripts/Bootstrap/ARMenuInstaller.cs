using System;
using System.IO;
using System.Linq;
using C2Eat.AR;
using C2Eat.Domain;
using C2Eat.Services;
using C2Eat.UI;
using UnityEngine;

namespace C2Eat.Bootstrap
{
    /// <summary>
    /// Connects the ARMenu scene's UI and AR view to the app services.
    /// </summary>
    public sealed class ARMenuInstaller : MonoBehaviour
    {
        [SerializeField] private ARMenuHud hud;
        [SerializeField] private DishSelectorBar dishSelector;
        [SerializeField] private DishPresenter dishPresenter;
        [SerializeField] private CartPopup cartPopup;
        [SerializeField] private DishInfoPanel dishInfoPanel;
        [SerializeField] private ToastMessage toast;
        [SerializeField] private ModeToggle modeToggle;
        [SerializeField] private OwnerPanel ownerPanel;
        [SerializeField] private DishForm dishForm;
        [SerializeField] private ConfirmDialog confirmDialog;
        [SerializeField] private ARTrackingMonitor trackingMonitor;
        [SerializeField] private StatusBanner statusBanner;

        private AppContext context;
        private Restaurant restaurant;
        private bool ownerMode;

        private void Start()
        {
            context = AppBootstrapper.Context;
            if (context == null)
            {
                Debug.LogError("[C2Eat] Services not found. Start Play Mode from the Boot scene.");
                return;
            }

            dishPresenter.Initialize(new DishModelFactory(context.DishModels, context.ModelStore));
            hud.Show(LeaveRestaurant, OpenCart, AddSelectedDishToCart, ShowSelectedDishInfo);
            modeToggle.Show(ownerMode, SetOwnerMode);
            ownerPanel.Show(AddDish, EditSelectedDish, AskToDeleteSelectedDish, AskToRestoreMenu,
                UploadModelForSelectedDish, RestorePlaceholderForSelectedDish, StepModelScale);
            SetOwnerMode(false); // every visit starts in Customer mode
            hud.SetDishActionsEnabled(false);
            hud.SetCartItemCount(context.Cart.Cart.ItemCount);
            cartPopup.Hide();
            dishInfoPanel.Hide();
            dishForm.Hide();
            confirmDialog.Hide();
            context.Cart.Changed += OnCartChanged;
            trackingMonitor.Changed += RefreshStatus;
            dishPresenter.LoadingChanged += RefreshStatus;
            RefreshStatus();

            restaurant = context.RestaurantSelection.SelectedRestaurant;
            if (restaurant == null)
            {
                Debug.LogWarning("[C2Eat] AR menu opened without a selected restaurant.");
                return;
            }

            Debug.Log($"[C2Eat] AR menu opened for: {restaurant}");

            context.DishSelection.Clear(); // no dish shown until the user picks one
            context.DishSelection.SelectionChanged += OnDishSelectionChanged;
            ShowMenu();
        }

        private void OnDestroy()
        {
            if (context == null)
                return;

            context.DishSelection.SelectionChanged -= OnDishSelectionChanged;
            context.Cart.Changed -= OnCartChanged;
            trackingMonitor.Changed -= RefreshStatus;
            dishPresenter.LoadingChanged -= RefreshStatus;
        }

        private void RefreshStatus()
        {
            if (statusBanner == null)
                return; // Vuforia still reports changes while the scene is being destroyed

            ARStatus.For(trackingMonitor.IsCameraRunning, context.DishSelection.SelectedDish != null,
                trackingMonitor.IsMarkerTracked, dishPresenter.IsLoading, out string text, out bool busy);
            statusBanner.Show(text, busy);
        }

        private void ShowMenu() =>
            dishSelector.Show(context.Menu.GetDishes(restaurant.Id), context.DishSelection.Select);

        private void LeaveRestaurant()
        {
            context.Cart.Clear(); // the cart belongs to this restaurant visit
            context.Navigator.GoToRestaurantSelection();
        }

        private void AddSelectedDishToCart()
        {
            Dish dish = context.DishSelection.SelectedDish;
            if (dish == null)
                return;

            context.Cart.Add(dish);
            toast.Show(UiText.DishAdded(dish.Name));
            Debug.Log($"[C2Eat] Added to cart: {dish} (items: {context.Cart.Cart.ItemCount}, total: {context.Cart.Cart.Total})");
        }

        private void ShowSelectedDishInfo()
        {
            Dish dish = context.DishSelection.SelectedDish;
            if (dish != null)
                dishInfoPanel.Show(dish);
        }

        private void OpenCart()
        {
            cartPopup.Show(context.Cart.Cart.Lines, context.Cart.Cart.Total);
        }

        private void OnCartChanged()
        {
            hud.SetCartItemCount(context.Cart.Cart.ItemCount);
            if (cartPopup.IsOpen)
                cartPopup.Refresh(context.Cart.Cart.Lines, context.Cart.Cart.Total);
        }

        private void OnDishSelectionChanged(Dish dish)
        {
            dishSelector.SetSelected(dish);
            hud.SetDishActionsEnabled(dish != null);
            RefreshOwnerPanel();
            RefreshStatus();

            if (dish == null)
            {
                dishInfoPanel.Hide();
                dishPresenter.Clear();
                return;
            }

            if (dishInfoPanel.IsOpen)
                dishInfoPanel.Show(dish); // keep it open, now for the new dish

            ShowDishModel(dish, null);
            Debug.Log($"[C2Eat] Dish shown: {dish}");
        }

        /// <param name="messageWhenShown">Toast shown once the model is on screen (null for none).</param>
        private async void ShowDishModel(Dish dish, string messageWhenShown)
        {
            bool shown = await dishPresenter.ShowAsync(dish);
            if (shown && messageWhenShown != null && toast != null)
                toast.Show(messageWhenShown);
        }

        // ---------- Owner mode ----------

        private void SetOwnerMode(bool enabled)
        {
            ownerMode = enabled;
            hud.SetOwnerMode(enabled);
            ownerPanel.SetVisible(enabled);
            if (enabled)
            {
                cartPopup.Hide();
                dishInfoPanel.Hide();
            }
            RefreshOwnerPanel();
            Debug.Log($"[C2Eat] {(enabled ? "Owner" : "Customer")} mode");
        }

        private void RefreshOwnerPanel()
        {
            if (!ownerMode || restaurant == null)
                return;

            ownerPanel.SetRestoreMenuEnabled(context.Menu.HasOriginalDishChanges(restaurant.Id));

            Dish dish = context.DishSelection.SelectedDish;
            if (dish == null)
            {
                ownerPanel.ShowNoDishSelected();
                return;
            }

            bool hasUpload = context.ModelStore.TryGetModel(dish.Id, out StoredModel model);
            ownerPanel.ShowDish(dish.Name, hasUpload, ModelScale.ToPercent(hasUpload ? model.Scale : ModelScale.Default),
                context.ModelFilePicker.IsAvailable);
        }

        private void AddDish() =>
            dishForm.Show(null, details => SaveDish(() => context.Menu.AddDish(restaurant.Id, details)));

        private void EditSelectedDish()
        {
            Dish dish = context.DishSelection.SelectedDish;
            if (dish != null)
                dishForm.Show(dish, details => SaveDish(() => context.Menu.UpdateDish(restaurant.Id, dish.Id, details)));
        }

        private void SaveDish(Func<Dish> save)
        {
            Dish dish;
            try
            {
                dish = save();
            }
            catch (Exception exception) when (IsStorageError(exception))
            {
                Debug.LogException(exception);
                dishForm.ShowError(UiText.CouldNotSave); // the form stays open with what was typed
                return;
            }

            Debug.Log($"[C2Eat] Dish saved: {dish}");
            dishForm.Hide();
            context.Cart.UpdateDish(dish);
            ShowMenu();
            context.DishSelection.Select(dish);
            toast.Show(UiText.DishSaved);
        }

        private void AskToDeleteSelectedDish()
        {
            Dish dish = context.DishSelection.SelectedDish;
            if (dish != null)
                confirmDialog.Show(UiText.DeleteDishQuestion(dish.Name), UiText.DeleteDishMessage, UiText.Delete, () => DeleteDish(dish));
        }

        private void DeleteDish(Dish dish)
        {
            if (!TryChangeMenu(() => context.Menu.RemoveDish(restaurant.Id, dish.Id)))
                return;

            try
            {
                context.ModelStore.RemoveModel(dish.Id);
            }
            catch (Exception exception) when (IsStorageError(exception))
            {
                Debug.LogException(exception); // the dish is already gone; only an unused file is left behind
            }

            Debug.Log($"[C2Eat] Dish deleted: {dish}");
            context.Cart.RemoveDish(dish.Id);
            context.DishSelection.Clear();
            ShowMenu();
            toast.Show(UiText.DishDeleted);
        }

        private void AskToRestoreMenu() =>
            confirmDialog.Show(UiText.RestoreOriginalMenu, UiText.RestoreOriginalMenuMessage, UiText.Restore, RestoreMenu);

        private void RestoreMenu()
        {
            if (!TryChangeMenu(() => context.Menu.RestoreOriginalDishes(restaurant.Id)))
                return;

            Debug.Log("[C2Eat] Original menu restored");
            foreach (Dish dish in context.Menu.GetDishes(restaurant.Id))
                context.Cart.UpdateDish(dish);

            string selectedId = context.DishSelection.SelectedDish?.Id;
            ShowMenu();
            if (selectedId != null)
                context.DishSelection.Select(context.Menu.GetDishes(restaurant.Id).First(d => d.Id == selectedId));
            RefreshOwnerPanel();
            toast.Show(UiText.OriginalMenuRestored);
        }

        /// <returns>False, after telling the user, if the change could not be written.</returns>
        private bool TryChangeMenu(Action change)
        {
            try
            {
                change();
                return true;
            }
            catch (Exception exception) when (IsStorageError(exception))
            {
                Debug.LogException(exception);
                toast.Show(UiText.CouldNotChangeMenu);
                return false;
            }
        }

        private static bool IsStorageError(Exception exception) =>
            exception is IOException || exception is UnauthorizedAccessException;

        private void UploadModelForSelectedDish()
        {
            Dish dish = context.DishSelection.SelectedDish;
            if (dish == null)
                return;

            string path = context.ModelFilePicker.PickGlbFile($"{UiText.ChooseGlbFile}: {dish.Name}");
            if (path == null)
                return; // cancelled

            try
            {
                context.ModelStore.SaveModel(dish.Id, path);
            }
            catch (InvalidModelFileException exception)
            {
                Debug.LogWarning($"[C2Eat] Upload rejected: {exception.Message}");
                toast.Show(UiText.InvalidGlbFile);
                return;
            }

            Debug.Log($"[C2Eat] Model uploaded for {dish}: {path}");
            RefreshOwnerPanel();
            ShowDishModel(dish, UiText.ModelUploaded);
        }

        private void RestorePlaceholderForSelectedDish()
        {
            Dish dish = context.DishSelection.SelectedDish;
            if (dish == null)
                return;

            context.ModelStore.RemoveModel(dish.Id);
            Debug.Log($"[C2Eat] Placeholder restored for {dish}");
            RefreshOwnerPanel();
            ShowDishModel(dish, UiText.PlaceholderRestored);
        }

        /// <param name="direction">-1 smaller, +1 larger, 0 back to 100 %.</param>
        private void StepModelScale(int direction)
        {
            Dish dish = context.DishSelection.SelectedDish;
            if (dish == null || !context.ModelStore.TryGetModel(dish.Id, out StoredModel model))
                return;

            float scale = direction == 0 ? ModelScale.Default : ModelScale.StepFrom(model.Scale, direction);
            context.ModelStore.SetScale(dish.Id, scale);
            dishPresenter.SetUploadedModelScale(scale);
            RefreshOwnerPanel();
        }
    }
}
