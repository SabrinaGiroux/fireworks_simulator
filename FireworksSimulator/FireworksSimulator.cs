using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ShapeLibrary;
using DrawingLibrary.Graphics;
using DrawingLibrary.Input;
using Fireworks;
using System;

namespace FireworksSimulator;
public class FireworksSimulator : Game
{
    private static ICustomMouse _mouse = CustomMouse.Instance;
    private static ICustomKeyboard _keyboard = CustomKeyboard.Instance;

    private IScreen _screen;

    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private Texture2D _shapeImage;

    private List<IParticle> _particles;
    private List<IShape> _shapes;
    private ShapesRenderer _shapeRenderer;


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
        _shapes = new List<IShape>();

        _particles = new List<IParticle>();

        base.Initialize();
    }
    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _shapeImage = new Texture2D(GraphicsDevice, 50, 50);
        // TODO: use this.Content to load your game content here
    }
    protected override void Update(GameTime gameTime)
    {
      
        // Update mouse input
        _mouse.Update();

        Vector2? mousePositionOrNull = _mouse.GetScreenPosition(_screen);
        if (mousePositionOrNull != null)
        {
            Vector2 mousePosition = (Vector2)mousePositionOrNull;

            if (_mouse.IsLeftButtonClicked())
            {
                // add a particle to be drawn
                IParticle particle = ParticleFactory.CreateParticle(mousePosition.X - 1, mousePosition.Y - 1, new Colour(255, 0, 0), 255);

                // add a random velocity between -10 and 10
                Random rand = new Random();
                float randNum = ((float)rand.NextDouble() * (10 + 10)) + 10;

                particle.ApplyVelocity(new Vector(0, -randNum));

                _particles.Add(particle);

            }
            else if (_mouse.IsRightButtonClicked())
            {
                // add a rectangle to be drawn
                _shapes.Add(ShapesFactory.CreateRectangle(mousePosition.X - 50, mousePosition.Y - 50, 100, 100, new Colour(0, 255, 0)));

            }
            else if (_mouse.IsMiddleButtonClicked())
            {
                _shapes.RemoveAll((shape) => { return true; });

            }
        }
 
        // move particles 
        foreach (IParticle particle in _particles)
        {

            particle.Update();
        }

        base.Update(gameTime);
    }
    protected override void Draw(GameTime gameTime)
    {

        _screen.Set();

        _shapeRenderer.Begin();

        GraphicsDevice.Clear(Color.CornflowerBlue);

        foreach (IParticle particle in _particles)
        {
            _shapeRenderer.DrawShape(particle.Circle, 3f);
        }

        _shapeRenderer.End();

        _screen.UnSet();

        _screen.Present(new SpritesRenderer(GraphicsDevice));
        
        base.Draw(gameTime);
    }
}