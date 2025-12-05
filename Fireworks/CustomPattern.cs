using System;
using ShapeLibrary;

namespace Fireworks;
public class CustomPattern : IExplosionPattern
{
    private Random _random = new Random();
    private int? _numberOfParticles;
    public int NumberOfParticles {
        get
        {
            if (_numberOfParticles == null)
            {
                _numberOfParticles = new Random().Next(50, 101);
            }
            return (int) _numberOfParticles;
        }
    }

    private Vector? _explosionVelocity;
    public Vector ExplosionVelocity {
        get
        {
            float x = (float)_random.NextDouble() * 5 - 2.5f;
            float y = (float)_random.NextDouble() * 5 - 2.5f;
            _explosionVelocity = new Vector(x, y);
            
            return (Vector) _explosionVelocity;
        }
    }
        
    private Vector? _launchVelocity;
    public Vector LaunchVelocity {

        get
        {
            if (_launchVelocity == null) {
                float x = (float)_random.NextDouble() * 5 - 2.5f;
                float y =  (float)_random.NextDouble() *  6 - 10;
                _launchVelocity = new Vector(x, y);
            }
            
            return (Vector) _launchVelocity;
        }
    }
    public int ExplosionLifeSpan
    {
        get
        {
            return _random.Next(100, 101);
        }
    }

    public int SecondaryParticles => _random.Next(1, 5);
}
