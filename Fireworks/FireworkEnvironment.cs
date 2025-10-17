using System;

namespace Fireworks;

public class FireworkEnvironment
{
    public List<IFirework> Fireworks { get; set; }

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
    }

    public void Clear()
    {
        if (Fireworks.Count >= 50)
        {
            Fireworks.Clear();
        }
    }

}
