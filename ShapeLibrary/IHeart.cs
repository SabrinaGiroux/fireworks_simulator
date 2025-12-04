namespace ShapeLibrary
{
    public interface IHeart : IShape
    {
        /// <summary>
        /// The size of the heart
        /// </summary>
        public float Size { get; }
        /// <summary>
        /// The location of the center of the heart
        /// </summary>
        public Vector Center { get; set; }
    }
}
