using System;


namespace ShapeLibrary;

public static class ColourFactory
{

    public static Colour CreateRandomColour(int minR = 0, int minG = 0, int minB = 0, int maxR = 255, int maxG = 255, int maxB = 255)
    {
        // create random colour
        Random rand = new Random();
        int r = rand.Next(minR, maxR);
        int g = rand.Next(minG, maxG);
        int b = rand.Next(minB, maxB);

        Colour randomColour = new Colour(r, g, b);

        return randomColour;
    }

}
