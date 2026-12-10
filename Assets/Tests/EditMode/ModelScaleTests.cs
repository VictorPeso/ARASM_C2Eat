using C2Eat.Services;
using NUnit.Framework;

namespace C2Eat.Tests.EditMode
{
    public class ModelScaleTests
    {
        [Test]
        public void StepsAreTenPercent()
        {
            Assert.AreEqual(1.1f, ModelScale.StepFrom(1f, +1), 1e-6f);
            Assert.AreEqual(0.9f, ModelScale.StepFrom(1f, -1), 1e-6f);
        }

        [Test]
        public void RepeatedStepsDoNotDrift()
        {
            float scale = 1f;
            for (int i = 0; i < 7; i++)
                scale = ModelScale.StepFrom(scale, +1);
            Assert.AreEqual(170, ModelScale.ToPercent(scale));
            for (int i = 0; i < 7; i++)
                scale = ModelScale.StepFrom(scale, -1);
            Assert.AreEqual(1f, scale, 1e-6f);
        }

        [Test]
        public void IsLimitedToTenAndThreeHundredPercent()
        {
            Assert.AreEqual(ModelScale.Min, ModelScale.StepFrom(0.1f, -1), 1e-6f);
            Assert.AreEqual(ModelScale.Max, ModelScale.StepFrom(3f, +1), 1e-6f);
        }
    }
}
