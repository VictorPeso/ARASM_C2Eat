using C2Eat.AR;
using C2Eat.Domain;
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
        [SerializeField] private ToastMessage toast;

        private AppContext context;

        private void Start()
        {
            context = AppBootstrapper.Context;
            if (context == null)
            {
                Debug.LogError("[C2Eat] Services not found. Start Play Mode from the Boot scene.");
                return;
            }

            hud.Show(LeaveRestaurant, OpenCart, AddSelectedDishToCart);
            hud.SetAddToCartEnabled(false);
            hud.SetCartItemCount(context.Cart.Cart.ItemCount);
            cartPopup.Hide();
            context.Cart.Changed += OnCartChanged;

            Restaurant restaurant = context.RestaurantSelection.SelectedRestaurant;
            if (restaurant == null)
            {
                Debug.LogWarning("[C2Eat] AR menu opened without a selected restaurant.");
                return;
            }

            Debug.Log($"[C2Eat] AR menu opened for: {restaurant}");

            context.DishSelection.Clear(); // no dish shown until the user picks one
            context.DishSelection.SelectionChanged += OnDishSelectionChanged;
            dishSelector.Show(context.MenuRepository.GetDishes(restaurant.Id), context.DishSelection.Select);
        }

        private void OnDestroy()
        {
            if (context == null)
                return;

            context.DishSelection.SelectionChanged -= OnDishSelectionChanged;
            context.Cart.Changed -= OnCartChanged;
        }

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
            hud.SetAddToCartEnabled(dish != null);

            if (dish == null)
            {
                dishPresenter.Clear();
                return;
            }

            if (!context.DishModels.TryGetModelPrefab(dish.ModelKey, out GameObject prefab))
            {
                Debug.LogError($"[C2Eat] No 3D model for '{dish.ModelKey}' in the Dish Model Catalog.");
                dishPresenter.Clear();
                return;
            }

            dishPresenter.Show(prefab);
            Debug.Log($"[C2Eat] Dish shown: {dish}");
        }
    }
}
