namespace ShapeLibraryTests;

using ShapeLibrary;
using static ShapeLibrary.Vector;

[TestClass]
public sealed class RectangleTest
{
    [TestMethod]
    public void InitializeVertices_ReturnTrue()
    {
        Rectangle r1 = new Rectangle(50, 50, 100, 100, new Colour(255, 0, 0));

        List<Vector> expectedList = new List<Vector>
        {
            new Vector(50, 50),
            new Vector(150, 50),
            new Vector(150, 150),
            new Vector(50, 150),
        };

        List<Vector> actualList = r1.Vertices;

        Assert.AreEqual(expectedList, actualList);
    

    }
}
