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
                for (int j = 0; j < fw.Particles.Count; j++)
                {
                    Fireworks.Add(new Firework(0,0, fw.Particles[j].Position.X, fw.Particles[j].Position.Y, 60, new ExplosionPattern()));
                }
                Fireworks.RemoveAt(i);
            }
            else
            {
                 Fireworks[i].Update();
            }
           

           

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

}
