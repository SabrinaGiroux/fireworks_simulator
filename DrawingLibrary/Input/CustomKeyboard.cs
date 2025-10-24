using Microsoft.Xna.Framework.Input;

namespace DrawingLibrary.Input
{
    public class CustomKeyboard : ICustomKeyboard
    {

        // customkeyboard singleton
        private static readonly CustomKeyboard _instance = new CustomKeyboard();
        public static CustomKeyboard Instance => _instance;


        private KeyboardState _previous;
        private KeyboardState _current;

        public CustomKeyboard() {
            _current = Keyboard.GetState();
            _previous = Keyboard.GetState();
        
        }

        /// <summary>
        /// Indicates if the key has been pressed.
        /// </summary>
        /// <param name="key">The key to check</param>
        /// <returns>If the key was clicked</returns>
        public bool IsKeyClicked(Keys key)
        {
            if (_previous.IsKeyDown(key) && _current.IsKeyUp(key)) {
                return true;
                
            }
            return false;

        }

        /// <summary>
        /// Indicates if the key is down
        /// </summary>
        /// <param name="key">The key to check</param>
        /// <returns>If the key is down</returns>
        public bool IsKeyDown(Keys key)
        {
            if (_previous.IsKeyDown(key) && _current.IsKeyDown(key))
            {
                return true;

            }
        return false;
        }
        /// <summary>
        /// Updates the status of the keyboard. Needs to be called in the update loop
        /// </summary>
        public void Update()
        {
            _previous = _current;
            _current = Keyboard.GetState();
        }
    }
}
