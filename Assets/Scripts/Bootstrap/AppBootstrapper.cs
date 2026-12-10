using System.IO;
using C2Eat.Data;
using C2Eat.Services;
using UnityEngine;

namespace C2Eat.Bootstrap
{
    /// <summary>
    /// Composition root. Lives in the Boot scene, creates the services once,
    /// keeps them alive across scenes and opens the restaurant selection.
    /// Only scene installers read <see cref="Context"/>; UI and AR receive what they need from them.
    /// </summary>
    public sealed class AppBootstrapper : MonoBehaviour
    {
        [SerializeField] private MenuDatabase menuDatabase;
        [SerializeField] private DishModelCatalog dishModelCatalog;

        [Header("Map")]
        [Tooltip("Tile server URL with {z}, {x} and {y}. OpenStreetMap requires the attribution shown on the map.")]
        [SerializeField] private string mapTileUrl = "https://tile.openstreetmap.org/{z}/{x}/{y}.png";
        [Tooltip("Identifies the app to the tile server, as the OpenStreetMap tile usage policy requires.")]
        [SerializeField] private string mapUserAgent = "C2Eat/0.1 (university AR project, EETAC-UPC)";

        public static AppContext Context { get; private set; }

        private bool isOwner;

        // Clears the static state when Domain Reload is disabled in Enter Play Mode settings.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Context = null;

        private void Awake()
        {
            if (Context != null)
            {
                Destroy(gameObject);
                return;
            }

            if (menuDatabase == null || dishModelCatalog == null)
            {
                Debug.LogError("[C2Eat] AppBootstrapper: assign Menu Database and Dish Model Catalog in the Boot scene.", this);
                return;
            }

            Context = new AppContext(
                new ScriptableObjectMenuRepository(menuDatabase),
                dishModelCatalog,
                new RestaurantSelectionService(),
                new DishSelectionService(),
                new CartService(),
                new SceneNavigator(),
                new CachedMapTileSource(mapTileUrl, mapUserAgent, Path.Combine(Application.persistentDataPath, "MapTiles")));
            isOwner = true;
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            if (isOwner)
                Context.Navigator.GoToRestaurantSelection();
        }
    }
}
