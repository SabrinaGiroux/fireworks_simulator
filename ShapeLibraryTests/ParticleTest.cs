namespace ShapeLibraryTests;

using Fireworks;
using ShapeLibrary;

[TestClass]
public sealed class ParticleTest
{
    [TestMethod]
    public void TestApplyGravity()
    {
        IParticle p = ParticleFactory.CreateParticle(100, 324, new Colour(0, 0, 0), 255);

        Assert.AreEqual(new Vector(0, 0), p.Acceleration);

        p.ApplyGravity();

        Assert.AreEqual(new Vector((float)0.0, (float)0.2), p.Acceleration);

    }

    [TestMethod]
    public void TestApplyVelocity()
    {
        IParticle p = ParticleFactory.CreateParticle(100, 324, new Colour(0, 0, 0), 255);

        p.ApplyVelocity(new Vector(10, 5));

        Assert.AreEqual(new Vector(10, 5), p.Velocity);

    }

    public void TestParticleUpdate()
    {
        IParticle p = ParticleFactory.CreateParticle(100, 100, new Colour(0, 0, 0), 1);

        p.Update();

        Assert.AreEqual(true, p.Done);
    }
    

}
