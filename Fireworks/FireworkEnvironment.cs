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
            Fireworks[i].Update();
        }
        Clear();
    }

    public void Clear()
    {
        if (Fireworks.Count >= 50)
        {
            Fireworks.Clear();
        }
    }

    public void SetColour(Colour colour)
    {
        foreach (Firework f in Fireworks)
        {
            foreach (Particle p in f.Particles)
            {
                p.Colour = colour;
                
            }
        }
    }

}
