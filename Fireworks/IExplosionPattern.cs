using ShapeLibrary;

namespace Fireworks
{
    public interface IExplosionPattern
    {
        public int NumberOfParticles { get; }
        public Vector ExplosionVelocity { get; }
        public Vector LaunchVelocity { get; }
        public int ExplosionLifeSpan { get; }

    }
}