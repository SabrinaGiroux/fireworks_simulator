namespace ShapeLibrary;

public struct Colour
{

    public int Red { get; }
    public int Green { get; }
    public int Blue { get; }

    public Colour(int red, int green, int blue)
    {
        this.Red = Validate(red);
        this.Green = Validate(green);
        this.Blue = Validate(blue);
    }

    // Addition / subtraction / multiplication overloads
    public static Colour operator + (Colour colourA, Colour colourB)
    {
        int red = Validate(colourA.Red + colourB.Red);
        int green = Validate(colourA.Green + colourB.Green);
        int blue = Validate(colourA.Blue + colourB.Blue);

        return new Colour(red, green, blue);
    }

    public static Colour operator - (Colour colourA, Colour colourB)
    {
        int red = Validate(colourA.Red - colourB.Red);
        int green = Validate(colourA.Green - colourB.Green);
        int blue = Validate(colourA.Blue - colourB.Blue);

        return new Colour(red, green, blue);
    }

    public static Colour operator * (Colour colourA, int scale)
    {
        int red = Validate(colourA.Red * scale);
        int green = Validate(colourA.Green * scale);
        int blue = Validate(colourA.Blue * scale);

        return new Colour(red, green, blue);
    }

    // Equals overloads
    public static bool operator ==(Colour colourA, Colour colourB)
    {
        if (colourA.Red == colourB.Red && colourA.Green == colourB.Green && colourA.Blue == colourB.Blue)
        {
            return true;
        }
        return false;
    }

    public static bool operator !=(Colour colourA, Colour colourB)
    {
        if (colourA.Red != colourB.Red || colourA.Green != colourB.Green || colourA.Blue != colourB.Blue)
        {
            return true;
        }
        return false;
    }

    private static int Validate(int colour)
    {
        if (colour > 255)
        {
            return 255;
        }
        else if (colour < 0)
        {
            return 0;
        }
        else
        {
            return colour;
        }
    }

    public override string ToString()
    {
        return $"rgb({this.Red}, {this.Green}, {this.Blue})";
    }

    
}
