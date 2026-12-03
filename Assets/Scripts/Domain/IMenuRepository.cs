using System.Collections.Generic;

namespace C2Eat.Domain
{
    /// <summary>
    /// Read access to restaurant and menu data, independent of where it is stored
    /// (local assets today, a remote service in the future).
    /// </summary>
    public interface IMenuRepository
    {
        IReadOnlyList<Restaurant> GetRestaurants();
    }
}
