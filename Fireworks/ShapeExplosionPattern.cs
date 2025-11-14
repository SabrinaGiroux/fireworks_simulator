using ShapeLibrary;

namespace Fireworks
{
    public class ShapeExplosionPattern : IExplosionPattern
    {
        private Random _random = new Random();
        private List<Vector> _explosionVelocities;
        private int _currentIndex = 0;

        public int NumberOfParticles { get; }
        private Vector? _explosionVelocity;
        public Vector ExplosionVelocity {
            get
            {
                if (_currentIndex <= _explosionVelocities.Count){
                    _explosionVelocity = _explosionVelocities[_currentIndex];
                    _currentIndex++;
                }
                
                return (Vector)_explosionVelocity!;
            }
        }
            

        private Vector? _launchVelocity;
        public Vector LaunchVelocity {
            get {
                if (_launchVelocity == null)
                {
                    _launchVelocity = new Vector(0, (float)_random.NextDouble() * (-10 + 6) - 10);
                }
                return (Vector)  _launchVelocity;
            }
        }


        public int ExplosionLifeSpan
        {
            get
            {
                return 255;

            }
        }

        public ShapeExplosionPattern(IShape shape)
        {
            NumberOfParticles = 200;
            _explosionVelocities = new List<Vector>();

            // Get list of all explosion vectors
            foreach (Vector vector in shape.Vertices)
            {
                // Normalize the vector
                Vector normalized;
                float magnitude = Vector.Magnitude(vector);

                if (magnitude > 0)
                {
                    normalized = vector / magnitude;
                }
                else
                {
                    normalized = new Vector(0, 0);
                }

                // Add vector to explosion veloctiy 
                if (shape.Vertices.Count == 4)
                {
                    for (int i = 0; i < 49; i++)
                    {
                        Vector newVector;

                        float newX = normalized.X * (float)(i * 0.1);
                        float newY = normalized.Y * (float)(i * 0.1);

                        newVector = new Vector(newX, newY);

                        
                        _explosionVelocities.Add(newVector);
                    }
                }
                _explosionVelocities.Add(normalized);
            }
        }

    }
}