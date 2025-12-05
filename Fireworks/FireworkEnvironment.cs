using System;
using ShapeLibrary;

namespace Fireworks;

public class FireworkEnvironment
{
    public List<IFirework> Fireworks { get; set; }

    public FireworkEnvironment()
    {
        Fireworks = new List<IFirework>();
    }

    public void AddFireworks(Firework f)
    {
        Fireworks.Add(f);
        f.Launch();

    }

    public void UpdateFireworks()
    {
        for (int i = 0; i < Fireworks.Count; i++)
        {
            Firework fw = (Firework) Fireworks[i];

            if (fw.Exploded && fw.ExplosionPattern is CustomPattern)
            {
                for (int j = 0; j < ((CustomPattern)fw.ExplosionPattern).SecondaryParticles; j++)
                {
                    Firework newFw = new Firework(0,0, fw.Launcher.Position.X, fw.Launcher.Position.Y, ColourFactory.CreateRandomColour(), new CustomPattern());
                    AddFireworks(newFw);
                    
                }
                Fireworks.RemoveAt(i);
                continue;
            }
        
            Fireworks[i].Update();
            
           
        }
        Clear();
    }

    public void Clear()
    {
        if (Fireworks.Count >= 100)
        {
            Fireworks.Clear();
        }
    }

    public void SetColour(List<int> colourSettings)
    {
        foreach (Firework f in Fireworks)
        {
            Colour colour = ColourFactory.CreateRandomColour(colourSettings[0], colourSettings[1], colourSettings[2],  colourSettings[3], colourSettings[4], colourSettings[5]);

            f.Launcher.Colour = colour;
            foreach (Particle p in f.Particles)
            {
                colour = ColourFactory.CreateRandomColour(colourSettings[0], colourSettings[1], colourSettings[2],  colourSettings[3], colourSettings[4], colourSettings[5]);

                p.Colour = colour;
            }
        }
    }

}
