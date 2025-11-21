using ShapeLibrary;

namespace Fireworks
{
    public interface IParticle
    {
        /// <summary>
        /// Acceleration of the particle
        /// </summary>
        public Vector Acceleration { get; }
        /// <summary>
        /// Velocity of the Particle
        /// </summary>
        public Vector Velocity { get; }
        /// <summary>
        /// Position of the particle
        /// </summary>
        public Vector Position { get; }
        
        /// <summary>
        /// The circle representing the particle
        /// </summary>
        public ICircle Circle { get; }
        /// <summary>
        /// Colour of the particle
        /// </summary>
        public Colour Colour { get; set; }

        /// <summary>
        /// Returns true of the particle has expired based on its lifespan.
        /// </summary>
        public bool Done { get; }

        /// <summary>
        /// Sets the acceleration due to gravity. Note, this should be set to a constant
        /// </summary>
        public void ApplyGravity();
        /// <summary>
        /// Adds the velocity to the particle
        /// </summary>
        /// <param name="velocity">The velocity to be added to the particle</param>
        public void ApplyVelocity(Vector velocity);

        /// <summary>
        /// Updates the position, velocity, and acceleration of the particle. 
        /// Also updates the position of the circle.
        /// Updates the lifespan by decreasing it by 1
        /// </summary>
        public void Update();
    }
}