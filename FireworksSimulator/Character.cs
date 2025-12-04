using System;
using System.Runtime.CompilerServices;
using Fireworks;
using ShapeLibrary;

namespace FireworksSimulator;

internal class Character
{
    public float X;
    public float Y;
    
    public Character(float x, float y)
    {
        if (x < 0 || y < 0)
        {
            throw new Exception("Character x and y must be above 0!");
        }

        X = x;
        Y = y;
    }

    public void Move(float movement)
    {
        X += movement;
    }

    public Firework CreateFirework(float x, float y)
    {
        return new Firework(0, 0, x, y, ColourFactory.CreateRandomColour(), new ExplosionPattern());
    }
}
