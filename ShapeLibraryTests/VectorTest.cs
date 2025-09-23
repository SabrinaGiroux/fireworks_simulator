namespace ShapeLibraryTests;

using ShapeLibrary;
using static ShapeLibrary.Vector;

[TestClass]
public sealed class VectorTest
{
    [TestMethod]
    public void AddVectors_ReturnTrue()
    {
        Vector v1 = new Vector(20, 3);
        Vector v2 = new Vector(6, 42);

        Vector newVector = v1 + v2;

        Assert.AreEqual(26, newVector.X);
        Assert.AreEqual(45, newVector.Y);

    }

    [TestMethod]
    public void SubtractVectors_ReturnTrue()
    {
        Vector v1 = new Vector(20, 13);
        Vector v2 = new Vector(6, 5);

        Vector newVector = v1 - v2;

        Assert.AreEqual(14, newVector.X);
        Assert.AreEqual(8, newVector.Y);

    }

    [TestMethod]
    public void MultiplyVectors_ReturnTrue()
    {
        Vector v1 = new Vector(20, 13);
        int scalar = 3;

        Vector newVector = v1 * scalar;

        Assert.AreEqual(60, newVector.X);
        Assert.AreEqual(39, newVector.Y);
    }

    [TestMethod]
    public void DivideVectors_ReturnTrue()
    {
        Vector v1 = new Vector(20, 48);
        int scalar = 4;

        Vector newVector = v1 / scalar;

        Assert.AreEqual(5, newVector.X);
        Assert.AreEqual(12, newVector.Y);
    }


    [TestMethod]
    public void GetMagnitude_ReturnTrue()
    {
        Vector v1 = new Vector(0, 1);

        double magnitude = Magnitude(v1);

        Assert.AreEqual(1, magnitude);
    }

    [TestMethod]
    public void GetNormalized_ReturnTrue()
    {
        Vector v1 = new Vector(0, 2);

        double magnitude = Magnitude(v1);

        Vector normalizedVector = v1 / magnitude;

        Assert.AreEqual(1, normalizedVector.Y);
    }
}
