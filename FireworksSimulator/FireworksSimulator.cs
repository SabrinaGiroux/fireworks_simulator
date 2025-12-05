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

    private List<int> _colourSettings;

    private Texture2D _fadeTexture;

    private Character _character;
    private Texture2D _characterImage;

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

        _colourSettings = [0, 0, 0, 255, 255, 255];

        _character = null;

        base.Initialize();
    }
    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _shapeImage = new Texture2D(GraphicsDevice, 50, 50);
        _characterImage = Content.Load<Texture2D>("fireworkCharacter");

        _fadeTexture = new Texture2D(GraphicsDevice, 1, 1);

        _fadeTexture.SetData(new[] { Color.White });
    }
    protected override void Update(GameTime gameTime)
    {

        // Update keyboard input
        _keyboard.Update();

        if (_keyboard.IsKeyClicked(Keys.Space))
        {
            Colour randomColour = ColourFactory.CreateRandomColour(_colourSettings[0], _colourSettings[1], _colourSettings[2],  _colourSettings[3], _colourSettings[4], _colourSettings[5]);

            // create firework
            Firework firework = new Firework(_screen.Width, _screen.Height, randomColour, new ExplosionPattern());
            _fireworkEnvironment.AddFireworks(firework);

        }

        else if (_keyboard.IsKeyClicked(Keys.C))
        {
            Colour randomColour = ColourFactory.CreateRandomColour(_colourSettings[0], _colourSettings[1], _colourSettings[2],  _colourSettings[3], _colourSettings[4], _colourSettings[5]);

            // Create circle
            IShape newCircle = ShapesFactory.CreateCircle(0,0, 1, randomColour);

            // create firework
            Firework firework = new Firework(_screen.Width, _screen.Height, randomColour, new ShapeExplosionPattern(newCircle));
            _fireworkEnvironment.AddFireworks(firework);

        }

        else if (_keyboard.IsKeyClicked(Keys.R))
        {
            Colour randomColour = ColourFactory.CreateRandomColour(_colourSettings[0], _colourSettings[1], _colourSettings[2],  _colourSettings[3], _colourSettings[4], _colourSettings[5]);

            // Create rectangle
            IShape newRectangle = ShapesFactory.CreateRectangle(0,0, 2,1, randomColour);

            // create firework
            Firework firework = new Firework(_screen.Width, _screen.Height, randomColour, new ShapeExplosionPattern(newRectangle));
            _fireworkEnvironment.AddFireworks(firework);

        }
        else if (_keyboard.IsKeyClicked(Keys.H))
        {
            Colour randomColour = ColourFactory.CreateRandomColour(_colourSettings[0], _colourSettings[1], _colourSettings[2],  _colourSettings[3], _colourSettings[4], _colourSettings[5]);

            // Create rectangle
            IShape newHeart = ShapesFactory.CreateHeart(0,0, (float)0.05, randomColour);

            // create firework
            Firework firework = new Firework(_screen.Width, _screen.Height, randomColour, new ShapeExplosionPattern(newHeart));
            _fireworkEnvironment.AddFireworks(firework);

        }
         else if (_keyboard.IsKeyClicked(Keys.L))
        {
            Colour randomColour = ColourFactory.CreateRandomColour(_colourSettings[0], _colourSettings[1], _colourSettings[2],  _colourSettings[3], _colourSettings[4], _colourSettings[5]);


            // create firework
            Firework firework = new Firework(_screen.Width, _screen.Height, randomColour, new CustomPattern());
            _fireworkEnvironment.AddFireworks(firework);

        }
        if (_keyboard.IsKeyClicked(Keys.P))
        {
            if (_character == null)
            {
                _character = new Character(_screen.Width/2, _screen.Height - 100);
            }
            else
            {
                _character = null;
            }
            
        }
        if (_keyboard.IsKeyDown(Keys.Left))
        {
            _character?.Move(-2);
        }
        else if (_keyboard.IsKeyDown(Keys.Right))
        {
            _character?.Move(2);
        }
        if (_keyboard.IsKeyClicked(Keys.Up) && _character != null)
        {
            _fireworkEnvironment.AddFireworks(_character.CreateFirework(_character.X, _character.Y));
        }

         // Update mouse input
        _mouse.Update();

        Vector2? mousePositionOrNull = _mouse.GetScreenPosition(_screen);
        if (mousePositionOrNull != null)
        {
            Vector2 mousePosition = (Vector2)mousePositionOrNull;

            if (_mouse.IsLeftButtonClicked())
            {
                _colourSettings = [0, 0, 0, 255, 255, 255];

                _fireworkEnvironment.SetColour(_colourSettings);

            }
            else if (_mouse.IsRightButtonClicked())
            {
                // Create red colours
                _colourSettings = [50, 0, 0, 255, 50, 50];

                _fireworkEnvironment.SetColour(_colourSettings);

            }
            else if (_mouse.IsMiddleButtonClicked())
            {
                // Create blue colours
                _colourSettings = [0, 0, 50, 50, 50, 255];

                _fireworkEnvironment.SetColour(_colourSettings);
            }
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

        // Draw character if they aren't null
        if (_character != null)
        {
            _spriteBatch.Begin();
            _spriteBatch.Draw(_characterImage,new Vector2(_character.X, _character.Y), null, Color.White, 0f, Vector2.Zero, 0.025f, SpriteEffects.None, 0f);
            _spriteBatch.End();
        }
       

        _spriteRenderer.Draw(_fadeTexture, new Rectangle(0, 0, _screen.Width, _screen.Height), Color.Black * 0.1f);

        _shapeRenderer.End();
        
        _spriteRenderer.End();

        _screen.UnSet();

        

        _screen.Present(_spriteRenderer);
        
        base.Draw(gameTime);
    }
}