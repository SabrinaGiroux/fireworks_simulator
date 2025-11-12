using ShapeLibrary;

namespace Fireworks
{
    public class ShapeExplosionPattern : IExplosionPattern
    {
        private List<Vector> _vertices;
        public int NumberOfParticles { get; }
        public Vector ExplosionVelocity { get; }
        public Vector LaunchVelocity { get; }

        public ShapeExplosionPattern(IShape shape)
        {
            _vertices = shape.Vertices;
            NumberOfParticles = _vertices.Count;

        }

    }
}