using System.IO;
using System.Threading.Tasks;
using C2Eat.AR;
using C2Eat.Domain;
using C2Eat.Services;
using NUnit.Framework;
using UnityEngine;

namespace C2Eat.Tests.EditMode
{
    public class UploadedModelTests
    {
        private string folder;
        private string glbFile;

        [SetUp]
        public void CreateTemporaryFolder()
        {
            folder = Path.Combine(Path.GetTempPath(), "C2EatTests", Path.GetRandomFileName());
            Directory.CreateDirectory(folder);
            glbFile = Path.Combine(folder, "source.glb");
            File.WriteAllBytes(glbFile, new byte[] { (byte)'g', (byte)'l', (byte)'T', (byte)'F', 2, 0, 0, 0 });
        }

        [TearDown]
        public void DeleteTemporaryFolder()
        {
            if (Directory.Exists(folder))
                Directory.Delete(folder, true);
        }

        private string StoreFolder => Path.Combine(folder, "store");

        [Test]
        public void Store_SavedModel_IsFoundByAnotherInstanceWithScaleOne()
        {
            new LocalModelStore(StoreFolder).SaveModel("paella", glbFile);

            Assert.IsTrue(new LocalModelStore(StoreFolder).TryGetModel("paella", out StoredModel model));
            Assert.AreEqual(1f, model.Scale);
            Assert.IsTrue(File.Exists(model.FilePath));
            Assert.IsFalse(new LocalModelStore(StoreFolder).TryGetModel("caesar-salad", out _));
        }

        [Test]
        public void Store_SetScale_IsPersistedAndClamped()
        {
            var store = new LocalModelStore(StoreFolder);
            store.SaveModel("paella", glbFile);

            store.SetScale("paella", 1.5f);
            new LocalModelStore(StoreFolder).TryGetModel("paella", out StoredModel model);
            Assert.AreEqual(1.5f, model.Scale);

            store.SetScale("paella", 1000f);
            store.TryGetModel("paella", out model);
            Assert.AreEqual(20f, model.Scale);
        }

        [Test]
        public void Store_Remove_DeletesFileAndEntry()
        {
            var store = new LocalModelStore(StoreFolder);
            store.SaveModel("paella", glbFile);
            store.TryGetModel("paella", out StoredModel model);
            string changed = null;
            store.ModelChanged += id => changed = id;

            store.RemoveModel("paella");

            Assert.IsFalse(store.TryGetModel("paella", out _));
            Assert.IsFalse(File.Exists(model.FilePath));
            Assert.AreEqual("paella", changed);
        }

        [Test]
        public void Store_RejectsFilesThatAreNotGlb()
        {
            string textFile = Path.Combine(folder, "notes.glb");
            File.WriteAllText(textFile, "hello");

            Assert.Throws<InvalidModelFileException>(() => new LocalModelStore(StoreFolder).SaveModel("paella", textFile));
            Assert.Throws<InvalidModelFileException>(() => new LocalModelStore(StoreFolder).SaveModel("paella", Path.Combine(folder, "missing.glb")));
        }

        [Test]
        public void Normalizer_CentresContentAndPutsItsBaseAtZero()
        {
            var root = new GameObject("Root");
            var content = new GameObject("Content");
            content.transform.SetParent(root.transform, false);
            GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube); // 1 m cube
            cube.transform.SetParent(content.transform, false);
            cube.transform.localPosition = new Vector3(3f, 5f, -2f);
            root.transform.SetPositionAndRotation(new Vector3(10, 0, 0), Quaternion.Euler(0, 45, 0));
            try
            {
                Assert.IsTrue(ModelNormalizer.PlaceOnBase(root.transform, content.transform));
                Assert.IsTrue(ModelNormalizer.TryGetBoundsInSpaceOf(root.transform, content.transform, out Bounds bounds));

                Assert.AreEqual(0f, bounds.center.x, 1e-4f);
                Assert.AreEqual(0f, bounds.center.z, 1e-4f);
                Assert.AreEqual(0f, bounds.min.y, 1e-4f);
                Assert.AreEqual(1f, bounds.size.y, 1e-4f);
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        [Test]
        public void Factory_DishWithoutUpload_UsesPlaceholder()
        {
            var placeholder = new GameObject("PlaceholderPrefab");
            var parent = new GameObject("Anchor");
            var dish = new Dish("paella", "Paella", DishCategory.MainCourse, 12.9m, "paella");
            var factory = new DishModelFactory(new SinglePrefabProvider(placeholder), new LocalModelStore(StoreFolder));
            try
            {
                Task<GameObject> creation = factory.CreateAsync(dish, parent.transform);

                Assert.IsTrue(creation.IsCompleted, "Placeholders are created without waiting.");
                Assert.IsNotNull(creation.Result);
                Assert.AreEqual(parent.transform, creation.Result.transform.parent);
                StringAssert.StartsWith("PlaceholderPrefab", creation.Result.name);
            }
            finally
            {
                Object.DestroyImmediate(parent);
                Object.DestroyImmediate(placeholder);
            }
        }

        private sealed class SinglePrefabProvider : IDishModelProvider
        {
            private readonly GameObject prefab;
            public SinglePrefabProvider(GameObject prefab) => this.prefab = prefab;

            public bool TryGetModelPrefab(string modelKey, out GameObject modelPrefab)
            {
                modelPrefab = prefab;
                return true;
            }
        }
    }
}
