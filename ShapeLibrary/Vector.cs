namespace ShapeLibrary;

public struct Vector
{
    public double X { get; }
    public double Y { get; }

    public Vector(double x, double y)
    {
        X = x;
        Y = y;
    }

    public Vector(Vector vector)
    {
        X = vector.X;
        Y = vector.Y;
    }


    public static Vector operator + (Vector a, Vector b)
    {
        double newX = a.X + b.X;
        double newY = a.Y + b.Y;

        return new Vector(newX, newY);
    }


    public static Vector operator - (Vector a, Vector b)
    {
        double newX = a.X - b.X;
        double newY = a.Y - b.Y;

        return new Vector(newX, newY);
    }


    public static Vector operator * (Vector a, double scale)
    {
        double newX = a.X * scale;
        double newY = a.Y * scale;

        return new Vector(newX, newY);
    }

    public static Vector operator / (Vector a, double scale)
    {
        double newX = a.X / scale;
        double newY = a.Y / scale;

        return new Vector(newX, newY);

    }

    public static double Magnitude(Vector vector)
    {
        return Math.Sqrt((vector.X * vector.X) + (vector.Y * vector.Y));
    }

    public static Vector Normalize(Vector vector)
    {
        // Divide vector by its own magnitude
        return vector / Magnitude(vector);
    }












}