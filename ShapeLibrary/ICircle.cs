namespace ShapeLibrary
{
    public interface ICircle : IShape
    {
        /// <summary>
        /// The radius of the circle
        /// </summary>
        public float Radius { get; }
        /// <summary>
        /// The location of the center of the circle
        /// </summary>
        public Vector Center { get; set; }
    }
}
