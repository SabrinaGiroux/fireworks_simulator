using ShapeLibrary;

namespace Fireworks
{
    public class ShapeExplosionPattern : IExplosionPattern
    {
        private Random _random = new Random();
        private List<Vector> _vertices;

        public int NumberOfParticles { get; }
        private Vector? _explosionVelocity;
        public Vector ExplosionVelocity {
            get
            {
                if (_explosionVelocity == null)
                {
                    int randomNum = _random.Next(NumberOfParticles+100);
                    _explosionVelocity = _vertices[randomNum];
                }
                return (Vector) _explosionVelocity;
            }
        }
            

        private Vector? _launchVelocity;
        public Vector LaunchVelocity {
            get {
                if (_launchVelocity == null)
                {
                    _launchVelocity = new Vector(0, ((float)_random.NextDouble() * (-10 + 6) - 10));
                }
                return (Vector)  _launchVelocity;
            }
        }

        public ShapeExplosionPattern(IShape shape)
        {
            _vertices = shape.Vertices;
            NumberOfParticles = _vertices.Count;

        }

    }
}