
using DrawingLibrary.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace DrawingLibrary.Input
{
    public class CustomMouse : ICustomMouse
    {

        // customMouse singleton
        private static readonly CustomMouse _instance = new CustomMouse();
        public static CustomMouse Instance => _instance;


        private MouseState _previous;
        private MouseState _current;

        public CustomMouse()
        {
            _current = Mouse.GetState();
            _previous = Mouse.GetState();
            WindowPosition = _current.Position;
        }

        /// <summary>
        /// Current mouse position with respect to the window
        /// </summary>
        public Point WindowPosition { get; set; }

        /// <summary>
        /// Converts the current mouse position to its relative position in the provided screen.
        /// Note, if the position is outside the area of the screen, the method returns null
        /// </summary>
        /// <param name="screen">The screen whose coordinate system the point must be converted to.</param>
        /// <returns>The converted point with respect to the screens coordinate system</returns>
        public Vector2? GetScreenPosition(IScreen screen)
        {
            float newX = 0;
            float newY = 0;

            Rectangle destinationRect = screen.CalculateDestinationRectangle();


            // get sx and sy of screen

            int sx = destinationRect.X;
            int sy = destinationRect.Y;

            // find difference between coordinates
            int differenceX = WindowPosition.X - sx;
            int differenceY = WindowPosition.Y - sy;

            // if difference is negative, return null
            if (differenceX < 0 || differenceY < 0)
            {
                return null;
            }

            // get sw, sh, windowWidth, windowHeight
            int sw = destinationRect.Width;
            int sh = destinationRect.Height;

            int windowWidth = screen.Width;
            int windowHeight = screen.Height;

            // use cross-multiplication to get values
            newX = (differenceX * windowWidth) / sw;
            newY = (differenceY * windowHeight) / sh;

            // return as a vector
            return new Vector2 (newX, newY);
        }


        public bool IsLeftButtonClicked()
        {
            if (_current.LeftButton == ButtonState.Released && _previous.LeftButton == ButtonState.Pressed)
            {
                return true;
            }
            return false;
        }
        public bool IsLeftButtonDown()
        {
            if (_current.LeftButton == ButtonState.Pressed && _previous.LeftButton == ButtonState.Pressed)
            {
                return true;
            }
            return false;
        }

        public bool IsLeftButtonUp()
        {
            if (_current.LeftButton == ButtonState.Released && _previous.LeftButton == ButtonState.Released)
            {
                return true;
            }
            return false;

        }

        public bool IsMiddleButtonClicked()
        {
            if (_current.MiddleButton == ButtonState.Released && _previous.MiddleButton == ButtonState.Pressed)
            {
                return true;
            }
            return false;

        }

        public bool IsMiddleButtonDown()
        {
            if (_current.MiddleButton == ButtonState.Pressed && _previous.MiddleButton == ButtonState.Pressed)
            {
                return true;
            }
            return false;

        }
        public bool IsRightButtonClicked()
        {
            if (_current.RightButton == ButtonState.Released && _previous.RightButton == ButtonState.Pressed)
            {
                return true;
            }
            return false;

        }
        public bool IsRightButtonDown()
        {
            if (_current.RightButton == ButtonState.Pressed && _previous.RightButton == ButtonState.Pressed)
            {
                return true;
            }
            return false;

        }

        /// <summary>
        /// Updates the states of the mouse. Needs to be called in an update loop
        /// </summary>
        public void Update()
        {
            _previous = _current;
            _current = Mouse.GetState();
            WindowPosition = _current.Position;
        }
    }
}
