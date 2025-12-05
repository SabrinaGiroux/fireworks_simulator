namespace ShapeLibraryTests;

using Moq;
using ShapeLibrary;
using Fireworks;

// Used Moq by looking at previous assignments from 3rd semester and using this documentation:
// https://github.com/devlooped/moq
[TestClass]
public sealed class FireworkTest
{

    private Mock<IExplosionPattern> _mockExplosionPattern = new Mock<IExplosionPattern>();

    // Found this in docs for mstest, runs before all unit tests
    // https://learn.microsoft.com/en-us/previous-versions/visualstudio/visual-studio-2013/ms245572(v=vs.120)
    [TestInitialize()]
    public void SetupMockExplosionPattern()
    {
        _mockExplosionPattern.Setup(mock => mock.NumberOfParticles).Returns(54);
        _mockExplosionPattern.Setup(mock => mock.ExplosionVelocity).Returns(new Vector(0, -6));
        _mockExplosionPattern.Setup(mock => mock.LaunchVelocity).Returns(new Vector(0, -6));
    }


    [TestMethod]
    public void AddFireworkTest()
    {
        Firework f = new Firework(157, 100, new Colour(100, 100, 100), _mockExplosionPattern.Object);
        FireworkEnvironment fireworkEnvironment = new FireworkEnvironment();

        fireworkEnvironment.AddFireworks(f);

        Assert.AreEqual(1, fireworkEnvironment.Fireworks.Count);
    }

    [TestMethod]
    public void ClearFireworksTest()
    {

        Firework f = new Firework(157, 100, new Colour(100, 100, 100), _mockExplosionPattern.Object);
        FireworkEnvironment fireworkEnvironment = new FireworkEnvironment();

        for (int i = 0; i < 101; i++)
        {
            fireworkEnvironment.AddFireworks(f);
        }

        fireworkEnvironment.Clear();
      

        Assert.AreEqual(0, fireworkEnvironment.Fireworks.Count);

    }

    [TestMethod]
    public void IsDone_FireworksExplodesTest()
    {
        Firework f = new Firework(157, 100, new Colour(100, 100, 100), _mockExplosionPattern.Object);
        FireworkEnvironment fireworkEnvironment = new FireworkEnvironment();

        fireworkEnvironment.AddFireworks(f);

        ((Particle)f.Launcher).Lifespan = 0;
        f.Update();

        // Ensure exploded particles are created 
        Assert.AreEqual(true, fireworkEnvironment.Fireworks[0].Particles.Count > 0);
    }
}
