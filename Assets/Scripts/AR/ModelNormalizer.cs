using UnityEngine;

namespace C2Eat.AR
{
    /// <summary>
    /// Places a model so that, in its root's space, it is centred horizontally and rests on y = 0.
    /// Scanned models have arbitrary pivots; after this they sit on the marker like the placeholders.
    /// </summary>
    public static class ModelNormalizer
    {
        /// <summary>
        /// Moves <paramref name="content"/> (a child of <paramref name="root"/>) so the meshes it contains
        /// are centred on the root's X/Z origin with their lowest point at the root's Y origin.
        /// </summary>
        /// <returns>False if the content has no meshes; nothing is moved then.</returns>
        public static bool PlaceOnBase(Transform root, Transform content)
        {
            if (!TryGetBoundsInSpaceOf(root, content, out Bounds bounds))
                return false;

            Vector3 offset = new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
            // The offset is in root space; the content's local position is in root space too
            // as long as the content is a direct child of the root.
            content.localPosition -= offset;
            return true;
        }

        /// <summary>Axis-aligned bounds of every mesh under <paramref name="content"/>, in <paramref name="space"/>'s local coordinates.</summary>
        public static bool TryGetBoundsInSpaceOf(Transform space, Transform content, out Bounds bounds)
        {
            bounds = default;
            bool any = false;
            Matrix4x4 worldToSpace = space.worldToLocalMatrix;

            foreach (Renderer renderer in content.GetComponentsInChildren<Renderer>(true))
            {
                Mesh mesh = MeshOf(renderer);
                if (mesh == null)
                    continue;

                Matrix4x4 meshToSpace = worldToSpace * renderer.transform.localToWorldMatrix;
                Bounds meshBounds = mesh.bounds;
                Vector3 min = meshBounds.min, max = meshBounds.max;
                for (int corner = 0; corner < 8; corner++)
                {
                    var point = new Vector3(
                        (corner & 1) == 0 ? min.x : max.x,
                        (corner & 2) == 0 ? min.y : max.y,
                        (corner & 4) == 0 ? min.z : max.z);
                    Vector3 inSpace = meshToSpace.MultiplyPoint3x4(point);
                    if (!any)
                    {
                        bounds = new Bounds(inSpace, Vector3.zero);
                        any = true;
                    }
                    else
                    {
                        bounds.Encapsulate(inSpace);
                    }
                }
            }

            return any;
        }

        private static Mesh MeshOf(Renderer renderer)
        {
            if (renderer is SkinnedMeshRenderer skinned)
                return skinned.sharedMesh;
            MeshFilter filter = renderer.GetComponent<MeshFilter>();
            return filter != null ? filter.sharedMesh : null;
        }
    }
}
