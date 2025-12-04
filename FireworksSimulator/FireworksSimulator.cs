using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Graphics;
using ShapeLibrary;
using DrawingLibrary.Graphics;
using DrawingLibrary.Input;
using Fireworks;
using System;
using System.Security.Cryptography;

namespace FireworksSimulator;
public class FireworksSimulator : Game
{
    private static ICustomMouse _mouse = CustomMouse.Instance;
    private static ICustomKeyboard _keyboard = CustomKeyboard.Instance;

    private IScreen _screen;

    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private Texture2D _shapeImage;

    private FireworkEnvironment _fireworkEnvironment;
    private List<IParticle> _particles;

    private List<IShape> _shapes;
    private ShapesRenderer _shapeRenderer;
    private SpritesRenderer _spriteRenderer;

    private Texture2D _fadeTexture;



    public FireworksSimulator()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
        Window.AllowUserResizing = true;
    }
    protected override void Initialize()
    {
        // TODO: Add your initialization logic here
        _screen = new Screen(GraphicsDevice, Window.ClientBounds.Width, Window.ClientBounds.Height);

        _shapeRenderer = new ShapesRenderer(GraphicsDevice);
        _spriteRenderer = new SpritesRenderer(GraphicsDevice);
        _shapes = new List<IShape>();

        _particles = new List<IParticle>();
        _fireworkEnvironment = new FireworkEnvironment();

        base.Initialize();
    }
    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _shapeImage = new Texture2D(GraphicsDevice, 50, 50);

        _fadeTexture = new Texture2D(GraphicsDevice, 1, 1);

        _fadeTexture.SetData(new[] { Color.White });
    }
    protected override void Update(GameTime gameTime)
    {

        // Update keyboard input
        _keyboard.Update();

        if (_keyboard.IsKeyClicked(Keys.Space))
        {
            // create random colour
            Random rand = new Random();
            int r = rand.Next(0, 255);
            int g = rand.Next(0, 255);
            int b = rand.Next(0, 255);

            Colour randomColour = new Colour(r, g, b);

            // create firework
            Firework firework = new Firework(_screen.Width, _screen.Height, randomColour, new ExplosionPattern());
            _fireworkEnvironment.AddFireworks(firework);

        }

        else if (_keyboard.IsKeyClicked(Keys.C))
        {
            // create random colour
            Random rand = new Random();
            int r = rand.Next(0, 255);
            int g = rand.Next(0, 255);
            int b = rand.Next(0, 255);

            Colour randomColour = new Colour(r, g, b);

            // Create circle
            IShape newCircle = ShapesFactory.CreateCircle(0,0, 1, randomColour);

            // create firework
            Firework firework = new Firework(_screen.Width, _screen.Height, randomColour, new ShapeExplosionPattern(newCircle));
            _fireworkEnvironment.AddFireworks(firework);

        }

        else if (_keyboard.IsKeyClicked(Keys.R))
        {
            // create random colour
            Random rand = new Random();
            int r = rand.Next(0, 255);
            int g = rand.Next(0, 255);
            int b = rand.Next(0, 255);

            Colour randomColour = new Colour(r, g, b);

            // Create rectangle
            IShape newRectangle = ShapesFactory.CreateRectangle(0,0, 2,1, randomColour);

            // create firework
            Firework firework = new Firework(_screen.Width, _screen.Height, randomColour, new ShapeExplosionPattern(newRectangle));
            _fireworkEnvironment.AddFireworks(firework);

        }
        else if (_keyboard.IsKeyClicked(Keys.H))
        {
            // create random colour
            Random rand = new Random();
            int r = rand.Next(0, 255);
            int g = rand.Next(0, 255);
            int b = rand.Next(0, 255);

            Colour randomColour = new Colour(r, g, b);

            // Create rectangle
            IShape newHeart = ShapesFactory.CreateHeart(0,0, (float)0.05, randomColour);

            // create firework
            Firework firework = new Firework(_screen.Width, _screen.Height, randomColour, new ShapeExplosionPattern(newHeart));
            _fireworkEnvironment.AddFireworks(firework);

        }
        else if (_keyboard.IsKeyClicked(Keys.L))
        {
            // create random colour
            Random rand = new Random();
            int r = rand.Next(0, 255);
            int g = rand.Next(0, 255);
            int b = rand.Next(0, 255);

            Colour randomColour = new Colour(r, g, b);

            // create firework
            Firework firework = new Firework(_screen.Width, _screen.Height, randomColour, new CustomPattern());
            _fireworkEnvironment.AddFireworks(firework);

        }


        // update fireworks

        _fireworkEnvironment.UpdateFireworks();

        base.Update(gameTime);
    }
    protected override void Draw(GameTime gameTime)
    {

        _screen.Set();

        _spriteRenderer.Begin(true);
        _shapeRenderer.Begin();

        GraphicsDevice.Clear(Color.Black);

        foreach (Firework firework in _fireworkEnvironment.Fireworks)
        {
            if (!firework.Exploded)
            {
                _shapeRenderer.DrawShape(firework.Launcher.Circle, 3f);
            }

            foreach (IParticle particle in firework.Particles)
            {
                if (!particle.Done)
                {
                     _shapeRenderer.DrawShape(particle.Circle, 3f);
                }
               
            }
        }


        _spriteRenderer.Draw(_fadeTexture, new Rectangle(0, 0, _screen.Width, _screen.Height), Color.Black * 0.1f);

        _shapeRenderer.End();
        
        _spriteRenderer.End();

        _screen.UnSet();

        

        _screen.Present(_spriteRenderer);
        
        base.Draw(gameTime);
    }
}