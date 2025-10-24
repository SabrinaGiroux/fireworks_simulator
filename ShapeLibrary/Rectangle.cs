using System.Drawing;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("ShapeLibraryTests")]

namespace ShapeLibrary
{
    internal class Rectangle : IRectangle
    {
        /// <summary>
        /// The x coord of the upper left corner of the rectangle
        /// </summary>
        public float X { get; }
        /// <summary>
        /// The y coord of the upper left corner of the rectangle
        /// </summary>
        public float Y { get; }
        /// <summary>
        /// The width of the rectangle
        /// </summary>
        public float Width { get; }
        /// <summary>
        /// The height of the rectangle
        /// </summary>
        public float Height { get; }
        /// <summary>
        /// The vertices of the rectangle
        /// </summary>
        public List<Vector> Vertices
        {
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
        /// The colour of the rectangle
        /// </summary>
        public Colour Colour { get; }




        public Rectangle(float x, float y, float width, float height, Colour colour)
        {
            this.X = x;
            this.Y = y;
            this.Width = width;
            this.Height = height;
            this.Colour = colour;
        }


        private void InitializeVertices()
        {
            this._vertices = new List<Vector>{
                new Vector(this.X,this.Y),
                new Vector(this.X + this.Width,this.Y),
                new Vector(this.X + this.Width,this.Y + this.Height),
                new Vector(this.X,this.Y + this.Height),
            };
        }
    }
}
