using System;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("ShapeLibraryTests")]

namespace ShapeLibrary;

internal class Heart : IHeart
{
    /// <summary>
    /// The size of the heart
    /// </summary>
    public float Size { get; }
    /// <summary>
    /// The location of the center of the heart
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


    internal Heart(float x, float y, float size, Colour colour)
	{
        Size = size;
        Center = new Vector(x, y);
        Colour = colour;
       

	}

    private void InitializeVertices()
    {
        int NUM_OF_POINTS = 200;

        // 1. Calculate the coordinates for each point of the heart
        _vertices = new List<Vector>();

        for (int i = 0; i < NUM_OF_POINTS; i++)
        {
            float t = (float)(i * 2 * Math.PI / NUM_OF_POINTS);

            float xi = 16 * (float) Math.Pow(Math.Sin(t), 3);
            float yi = (float) (13 *  Math.Cos(t) - 5 * Math.Cos(2*t) - 2 * Math.Cos(3*t) - Math.Cos(4*t)); 
            

            xi = -xi * (float) 0.05;
            yi = -yi * (float) 0.05;
            // 2. Add vector to Vertices
            _vertices.Add(new Vector(xi, yi));
        }    
    }
}
