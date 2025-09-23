namespace ShapeLibraryTests;

using ShapeLibrary;
using static ShapeLibrary.Colour;

[TestClass]
public sealed class ColourTest
{
    [TestMethod]
    public void AddColours_ReturnTrue()
    {
        Colour red = new Colour(255, 0, 0);
        Colour blue = new Colour(0, 0, 145);

        Colour purple = red + blue;

        Assert.AreEqual(255, purple.Red);
        Assert.AreEqual(145, purple.Blue);

    }

    [TestMethod]
    public void Equals_ReturnTrue()
    {
        Colour red = new Colour(140, 0, 0);
        Colour red2 = new Colour(140, 0, 0);

        bool equal = red == red2;

        Assert.AreEqual(true, equal);
    }

    [TestMethod]
    public void Equals_ReturnFalse()
    {
        Colour red = new Colour(140, 0, 0);
        Colour red2 = new Colour(140, 145, 200);

        bool equal = red == red2;

        Assert.AreEqual(false, equal);
    }


    [TestMethod]
    public void InvalidInputs_SetsTo255_0()
    {
        Colour colour = new Colour(1404, -3204, 4535);

        Assert.AreEqual(255, colour.Red);
        Assert.AreEqual(0, colour.Green);
        Assert.AreEqual(255,colour.Blue);
    }


}
