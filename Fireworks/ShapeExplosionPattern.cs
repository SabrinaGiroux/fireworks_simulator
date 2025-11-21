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
        public Vector ExplosionVelocity
        {
            get
            {
                if (_currentIndex <= _explosionVelocities.Count)
                {
                    _explosionVelocity = _explosionVelocities[_currentIndex];
                    _currentIndex++;
                }

                return (Vector)_explosionVelocity!;
            }
        }


        private Vector? _launchVelocity;
        public Vector LaunchVelocity
        {
            get
            {
                if (_launchVelocity == null)
                {
                    _launchVelocity = new Vector(0, (float)_random.NextDouble() * (-10 + 6) - 10);
                }
                return (Vector)_launchVelocity;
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
            _explosionVelocities = new List<Vector>();


            // Get list of all explosion vectors
            for (int i = 0; i < shape.Vertices.Count; i++)
            {
               Vector currentVector = shape.Vertices[i];
               Vector nextVector = shape.Vertices[(i + 1) % shape.Vertices.Count];

               List<Vector> addedVectors = CreateLine(currentVector, nextVector);

               foreach (Vector vector in addedVectors)
               {
                    Vector normalized = NormalizeVector(vector);
                    _explosionVelocities.Add(normalized);
                    
               }
               NumberOfParticles = _explosionVelocities.Count;
            }
        }

        /**
        * Creates a line between two vectors
        */
        private List<Vector> CreateLine(Vector pointA, Vector pointB)
        {
            List<Vector> addedVectors = new List<Vector>();

            // Calculate distance between points
            Vector vectorBetween = new Vector(pointB.X - pointA.X, pointB.Y - pointA.Y);

            float distance = Vector.Magnitude(vectorBetween);

            if (distance == 0)
            {
                // Return empty list of points
                return addedVectors;
            }

            Vector normalizedVector = vectorBetween / distance;
            for (double i = 0; i < distance; i+=0.1)
            {
                Vector newVector = pointA + normalizedVector * (float) i;

                _explosionVelocities.Add(newVector);
            }

            return addedVectors;
        }

        /**
        * Normalizes the vector given a vector
        */
        private Vector NormalizeVector(Vector v)
        {
            // Normalize the vector
            Vector normalized;
            float magnitude = Vector.Magnitude(v);

            if (magnitude > 0)
            {
                normalized = v / magnitude;
            }
            else
            {
                normalized = new Vector(0, 0);
            }
            return normalized;
        }

    }
}