using System;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("ShapeLibraryTests")]

namespace ShapeLibrary;

internal class Circle : ICircle
{
    /// <summary>
    /// The radius of the circle
    /// </summary>
    public float Radius { get; }
    /// <summary>
    /// The location of the center of the circle
    /// </summary>
    public Vector Center { get; set; }
    /// <summary>
    /// The vertices that make up the shape.
    /// The list of vertices is created automatically when the property is accessed and cached
    /// </summary>
    public List<Vector> Vertices {
        get
        {
            if (_vertices == null)
            {
                InitializeVertices();
            }
            return _vertices!;
        }
    }
    private List<Vector>? _vertices;

    /// <summary>
    /// The color of the shape
    /// </summary>
    public Colour Colour { get; }


    internal Circle(float x, float y, float radius, Colour colour)
	{
        Radius = radius;
        Center = new Vector(x, y);
        Colour = colour;
       

	}

    private void InitializeVertices()
    {
        int NUM_OF_POINTS = 200;

        // 1. Divide the circle into equal angles
        float q = (float)(2 * Math.PI) / NUM_OF_POINTS;

        // 2. Calculate the coordinates for each point
        _vertices = new List<Vector>();

        for (int i = 0; i < NUM_OF_POINTS; i++)
        {
            float qi = i * q;

            float xi = Center.X + (float) (Radius * Math.Cos(qi));
            float yi = Center.Y + (float) (Radius * Math.Sin(qi));
            
            // 3. Add vector to Vertices
            _vertices.Add(new Vector(xi, yi));
        }    
    }
}
