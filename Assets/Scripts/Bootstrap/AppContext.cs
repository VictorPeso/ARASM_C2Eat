using C2Eat.Domain;
using C2Eat.Services;

namespace C2Eat.Bootstrap
{
    /// <summary>
    /// The application's services, created once by <see cref="AppBootstrapper"/>.
    /// </summary>
    public sealed class AppContext
    {
        public IMenuRepository MenuRepository { get; }
        public RestaurantSelectionService RestaurantSelection { get; }
        public SceneNavigator Navigator { get; }

        public AppContext(IMenuRepository menuRepository, RestaurantSelectionService restaurantSelection, SceneNavigator navigator)
        {
            MenuRepository = menuRepository;
            RestaurantSelection = restaurantSelection;
            Navigator = navigator;
        }
    }
}
