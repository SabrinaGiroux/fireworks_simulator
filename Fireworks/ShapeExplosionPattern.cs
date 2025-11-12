using ShapeLibrary;

namespace Fireworks
{
    public class ShapeExplosionPattern : IExplosionPattern
    {
        public int NumberOfParticles { get; }
        public Vector ExplosionVelocity { get; }
        public Vector LaunchVelocity { get; }

        public ShapeExplosionPattern(IShape shape)
        {

            
        }

    }
}