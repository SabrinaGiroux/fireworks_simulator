using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using ShapeLibrary;
using DrawingLibrary.Graphics;
using DrawingLibrary.Input;

namespace FireworksSimulator;
public class FireworksSimulator : Game
{
    private static ICustomMouse _mouse = CustomMouse.Instance;
    private static ICustomKeyboard _keyboard = CustomKeyboard.Instance;

    private IScreen _screen;

    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private Texture2D _shapeImage;

    private List<IShape> _shapes;
    private ShapesRenderer _shapeRenderer;


    public FireworksSimulator()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }
    protected override void Initialize()
    {
        // TODO: Add your initialization logic here
        _screen = new Screen(GraphicsDevice, Window.ClientBounds.Width, Window.ClientBounds.Height);

        _shapeRenderer = new ShapesRenderer(GraphicsDevice);
        _shapes = new List<IShape>();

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
                // add a circle to be drawn
                _shapes.Add(ShapesFactory.CreateCircle(mousePosition.X, mousePosition.Y, 50, new Colour(255, 0, 0)));
            }
            else if (_mouse.IsRightButtonClicked())
            {
                 // add a rectangle to be drawn
                _shapes.Add(ShapesFactory.CreateRectangle(mousePosition.X, mousePosition.Y, 100, 100, new Colour(255, 0, 0)));

            }
            else if (_mouse.IsMiddleButtonClicked())
            {
                _shapes.RemoveAll((shape) => { return true; });

            }
        }

        // TODO: Add your update logic here
        base.Update(gameTime);
    }
    protected override void Draw(GameTime gameTime)
    {
       

        _shapeRenderer.Begin();

        GraphicsDevice.Clear(Color.CornflowerBlue);

        foreach (IShape shape in _shapes){
            _shapeRenderer.Draw(_shapeImage, new Vector2(150, 150), Color.White);
        }

        _shapeRenderer.End();

        
        base.Draw(gameTime);
    }
}