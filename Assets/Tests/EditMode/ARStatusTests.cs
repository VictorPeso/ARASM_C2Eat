using C2Eat.UI;
using NUnit.Framework;

namespace C2Eat.Tests.EditMode
{
    public class ARStatusTests
    {
        [Test]
        public void CameraStartingComesFirst()
        {
            ARStatus.For(cameraRunning: false, dishSelected: true, markerTracked: false, modelLoading: true, out string text, out bool busy);
            Assert.AreEqual(UiText.StartingCamera, text);
            Assert.IsTrue(busy);
        }

        [Test]
        public void AsksForTheMarkerOnlyOnceADishIsChosen()
        {
            ARStatus.For(true, dishSelected: false, markerTracked: false, modelLoading: false, out string noDish, out _);
            Assert.IsNull(noDish);

            ARStatus.For(true, dishSelected: true, markerTracked: false, modelLoading: false, out string withDish, out bool busy);
            Assert.AreEqual(UiText.PointAtMarker, withDish);
            Assert.IsFalse(busy);
        }

        [Test]
        public void ShowsLoadingWhileTheMarkerIsTracked()
        {
            ARStatus.For(true, true, markerTracked: true, modelLoading: true, out string text, out bool busy);
            Assert.AreEqual(UiText.LoadingModel, text);
            Assert.IsTrue(busy);
        }

        [Test]
        public void ShowsNothingWhenAllIsWell()
        {
            ARStatus.For(true, true, true, false, out string text, out bool busy);
            Assert.IsNull(text);
            Assert.IsFalse(busy);
        }
    }
}
