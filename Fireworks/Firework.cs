namespace Fireworks;

using ShapeLibrary;

public class Firework : IFirework
{
    /// <summary>
    /// Indicates if the firework has exploded
    /// </summary>
    public bool Exploded { get; set; }

    /// <summary>
    /// The launched particle before the firework explodes
    /// </summary>
    public IParticle Launcher { get; set; }
    /// <summary>
    /// The particles representing the exploded firework
    /// </summary>
    public List<IParticle> Particles { get; set; }

    public IExplosionPattern ExplosionPattern { get; }


    /// <summary>
    /// Constructor that creates a launcher particle whose lifespan is rando
    /// and that starts at a random x coordinate within the width
    /// </summary>
    /// <param name="width"></param>
    /// <param name="height"></param>
    /// <param name="explosionPattern"></param>
    public Firework(float width, float height, Colour colour, IExplosionPattern explosionPattern)
    {
        Random random = new Random();

        int lifespan = random.Next(50, 60);

        float x = ((float)random.NextDouble() * width);

        this.Launcher = ParticleFactory.CreateParticle(x, height,colour, lifespan);
        this.ExplosionPattern = explosionPattern;
        this.Exploded = false;
        this.Particles = new List<IParticle>();
    }

    public Firework(float width, float height, float x, float y, Colour colour, IExplosionPattern explosionPattern)
    {
        Random random = new Random();

        int lifespan = random.Next(50, 60);

        this.Launcher = ParticleFactory.CreateParticle(x, y, colour, lifespan);
        this.ExplosionPattern = explosionPattern;
        this.Exploded = false;
        this.Particles = new List<IParticle>();
    }


    /// <summary>
    /// Launches the Firework
    /// </summary>
    public void Launch()
    {
        if (!Exploded)
        {
            this.Launcher.ApplyVelocity(ExplosionPattern.LaunchVelocity);
            this.Launcher.ApplyGravity();
        }
    }

    /// <summary>
    /// Explode the Firework.
    /// Appply velocity of explosion velocity
    /// </summary>
    private void Explode()
    {
        // when firework explodes, add 60-100 particles to the Particles list once
        for (int i = 0; i < ExplosionPattern.NumberOfParticles; i++)
        {
            int lifespan = new Random().Next(50, 100);
            
            IParticle newParticle = ParticleFactory.CreateParticle(Launcher.Position.X, Launcher.Position.Y, new Colour(Launcher.Colour.Red + lifespan, Launcher.Colour.Green + lifespan,Launcher.Colour.Blue + lifespan), lifespan);
            newParticle.ApplyVelocity(Launcher.Velocity + ExplosionPattern.ExplosionVelocity);
            // newParticle.ApplyGravity();
            Particles.Add(newParticle);
           
        }
    }
    

    /// <summary>
    /// Updates the fireworks state. 
    /// Once the lifespan of the Launcher reaches zero, the firework explodes.
    /// When exploding the firework creates between 60-100 particles. 
    /// The exploded particles have a new velocity based on IExplosionPattern 
    /// and the velocity of the launcher. When the lifespan of the explosion particles
    /// reaches zero they are removed
    /// </summary>
    public void Update()
    {
        // check if the launcher has exploded
        if (((Particle)this.Launcher).Lifespan <= 0 && !Exploded)
        {
            Exploded = true;

            // Only explode if not custom pattern
            if (ExplosionPattern is not CustomPattern)
            {
                this.Explode();
            }
            
        }

        Launcher.Update();
        

        if (Exploded)
        {

            // check the if the exploded particles lifespans are over and remove them if yes
            for (int i = 0; i < Particles.Count; i++)
            {
                Particles[i].Update();
                if (((Particle)Particles[i]).Lifespan <= 0)
                {
                    Particles.RemoveAt(i);
                }
            }
        }
    }

}
