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

        String expectedList = "(50, 50), (150, 50), (150, 150), (50, 150), ";
        String actualList = "";

        foreach (Vector vertex in r1.Vertices) {
            actualList += $"({vertex.X}, {vertex.Y}), ";
        }
        

        Assert.AreEqual(expectedList, actualList);
    

    }
}
