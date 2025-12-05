using ShapeLibrary;
using System.Runtime.CompilerServices;


[assembly: InternalsVisibleTo("ShapeLibraryTests")]
namespace Fireworks
{
    internal class Particle : IParticle
    {
        /// <summary>
        /// Acceleration of the particle
        /// </summary>
        public Vector Acceleration { get; set; }
        /// <summary>
        /// Velocity of the Particle
        /// </summary>
        public Vector Velocity { get; set; }
        /// <summary>
        /// Position of the particle
        /// </summary>
        public Vector Position { get; set; }

        /// <summary>
        /// The circle representing the particle
        /// </summary>
        public ICircle Circle { get; set; }
        /// <summary>
        /// Colour of the particle
        /// </summary>
        public Colour Colour { get; set; }

        /// <summary>
        /// Returns true of the particle has expired based on its lifespan.
        /// </summary>
        public bool Done { get; set; }

        /// <summary>
        /// Returns the amount of frames until the particle expires
        /// </summary>
        public int Lifespan { get; set; }


        internal Particle(float x, float y, Colour colour, int lifespan)
        {
            this.Position = new Vector(x, y);
            this.Colour = colour;
            this.Lifespan = lifespan;
            this.Velocity = new Vector(0, 0);
            this.Acceleration = new Vector(0, 0);
            this.Circle = ShapesFactory.CreateCircle(x, y, 1, Colour);
            this.Done = false;
        }


        /// <summary>
        /// Sets the acceleration due to gravity. Note, this should be set to a constant
        /// </summary>
        public void ApplyGravity()
        {
            Vector GRAVITY = new Vector((float)0.0, (float)0.2);
            this.Acceleration = GRAVITY;

        }
        /// <summary>
        /// Adds the velocity to the particle
        /// </summary>
        /// <param name="velocity">The velocity to be added to the particle</param>
        public void ApplyVelocity(Vector velocity)
        {
            this.Velocity = velocity;
        }

        /// <summary>
        /// Updates the position, velocity, and acceleration of the particle. 
        /// Also updates the position of the circle.
        /// Updates the lifespan by decreasing it by 1
        /// </summary>
        public void Update()
        {
            if (Lifespan == 0)
            {
                Done = true;
            }
            else
            {
                // update acceleration
                // ApplyGravity();

                // 1. find the new velocity
                Vector newVelocity = this.Acceleration + this.Velocity;

                ApplyVelocity(newVelocity);

                // 2. find the new position
                Vector newPosition = this.Velocity + this.Position;

                this.Position = newPosition;

                this.Circle = ShapesFactory.CreateCircle(Position.X, Position.Y, 1, Colour);

                // decrease lifespan by 1
                Lifespan -= 1;
            }
        }
    }
}