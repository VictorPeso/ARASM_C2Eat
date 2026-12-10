using GLTFast;
using UnityEngine;

namespace C2Eat.AR
{
    /// <summary>
    /// Keeps a glTF import alive while its model is in the scene and frees its meshes,
    /// materials and textures when the model is destroyed.
    /// </summary>
    public sealed class GltfImportOwner : MonoBehaviour
    {
        private GltfImport import;

        public void Own(GltfImport gltfImport) => import = gltfImport;

        private void OnDestroy()
        {
            import?.Dispose();
            import = null;
        }
    }
}
