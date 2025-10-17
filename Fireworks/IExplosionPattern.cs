using ShapeLibrary;

namespace Fireworks
{
    public interface IExplosionPattern
    {
        public int NumberOfParticles { get; }
        public Vector ExplosionVelocity { get; }
        public Vector LaunchVelocity { get; }

        // explosion velocity
        // float x = (float)_random.NextDouble() * 5 - 2.5f
        // float y = float_random... * 5 - 2.5f

        // launch velocity
        //Vector (0, random(-10, -6)
    }
}