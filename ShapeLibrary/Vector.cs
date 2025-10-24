namespace ShapeLibrary;

public struct Vector
{
    public float X { get; }
    public float Y { get; }

    public Vector(float x, float y)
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
        float newX = a.X + b.X;
        float newY = a.Y + b.Y;

        return new Vector(newX, newY);
    }


    public static Vector operator - (Vector a, Vector b)
    {
        float newX = a.X - b.X;
        float newY = a.Y - b.Y;

        return new Vector(newX, newY);
    }


    public static Vector operator * (Vector a, float scale)
    {
        float newX = a.X * scale;
        float newY = a.Y * scale;

        return new Vector(newX, newY);
    }

    public static Vector operator / (Vector a, float scale)
    {
        float newX = a.X / scale;
        float newY = a.Y / scale;

        return new Vector(newX, newY);

    }

    public static float Magnitude(Vector vector)
    {
        return (float) Math.Sqrt((vector.X * vector.X) + (vector.Y * vector.Y));
    }

    public static Vector Normalize(Vector vector)
    {
        // Divide vector by its own magnitude
        return vector / Magnitude(vector);
    }












}