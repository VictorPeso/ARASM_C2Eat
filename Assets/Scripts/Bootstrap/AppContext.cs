using C2Eat.Services;

namespace C2Eat.Bootstrap
{
    /// <summary>
    /// The application's services, created once by <see cref="AppBootstrapper"/>.
    /// </summary>
    public sealed class AppContext
    {
        public IMenuStore Menu { get; }
        public IDishModelProvider DishModels { get; }
        public RestaurantSelectionService RestaurantSelection { get; }
        public DishSelectionService DishSelection { get; }
        public CartService Cart { get; }
        public SceneNavigator Navigator { get; }
        public IMapTileSource MapTiles { get; }
        public ILocationProvider Location { get; }
        public IModelStore ModelStore { get; }
        public IModelFilePicker ModelFilePicker { get; }

        public AppContext(
            IMenuStore menu,
            IDishModelProvider dishModels,
            RestaurantSelectionService restaurantSelection,
            DishSelectionService dishSelection,
            CartService cart,
            SceneNavigator navigator,
            IMapTileSource mapTiles,
            ILocationProvider location,
            IModelStore modelStore,
            IModelFilePicker modelFilePicker)
        {
            Menu = menu;
            DishModels = dishModels;
            RestaurantSelection = restaurantSelection;
            DishSelection = dishSelection;
            Cart = cart;
            Navigator = navigator;
            MapTiles = mapTiles;
            Location = location;
            ModelStore = modelStore;
            ModelFilePicker = modelFilePicker;
        }
    }
}
