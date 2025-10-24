using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace DrawingLibrary.Graphics
{
    public class Screen : IScreen
    {
        public int Height { get; }

        public int Width { get; }

        RenderTarget2D RenderTarget { get; set; }

        GraphicsDevice GraphicDevice { get; set; }

        private bool _isDisposed;

        public Screen(GraphicsDevice graphicDevice, int width, int height)
        {
            GraphicDevice = graphicDevice;
            // Used this to learn render target: https://docs.monogame.net/articles/getting_to_know/howto/graphics/HowTo_Create_a_RenderTarget.html
            RenderTarget = new RenderTarget2D(GraphicDevice, width, height, false, SurfaceFormat.Color, DepthFormat.None, 0, RenderTargetUsage.PreserveContents);
            Width = RenderTarget.Width;
            Height = RenderTarget.Height;
        }

        /// <summary>
        /// Draw sprites to the window. This is performed by using the spritesRenderer to begin drawing, 
        /// drawing with the computed rectangle, and ending the batch
        /// </summary>
        /// <param name="spritesRenderer">The sprites to be drawn</param>
        /// <param name="textureFiltering"></param>
        /// <exception cref="ArgumentNullException">Throws if sprites renderer is null</exception>
        /// 
        public void Present(ISpritesRenderer spritesRenderer, bool textureFiltering = true)
        {
            spritesRenderer.Begin(textureFiltering);

            Rectangle rectangle = CalculateDestinationRectangle();

            spritesRenderer.Draw(RenderTarget, rectangle, Color.White);

            spritesRenderer.End();
        }

        /// <summary>
        /// Enables drawing on the render target. This is done by setting the GraphicsDevice render target 
        /// to a render target object
        /// </summary>
        /// <exception cref="Exception">Throws if screen is already set</exception>
        public void Set()
        {
            if (GraphicDevice.GetRenderTargets().Length > 0)
            {
                throw new InvalidOperationException("Screen is alredy set");
            }
            GraphicDevice.SetRenderTarget(RenderTarget);
        }

        /// <summary>
        /// Removes drawing on the render target. This is done by setting the GraphicsDevice render target to null
        /// </summary>
        /// <exception cref="Exception">Throws if screen is already unset</exception>
        /// 
        public void UnSet()
        {
            if (GraphicDevice.GetRenderTargets().Length == 0)
            {
                throw new InvalidOperationException("Screen is alredy unset");
            }
            GraphicDevice.SetRenderTarget(null);
        }

        /// <summary>
        /// Computes the rectangle that fits inside the windows given the screen size. 
        /// Computes the aspect ratio of the window versus the screen and adds a border to either the top or bottom or to the left or right sides
        /// </summary>
        /// <returns>A rectangle whose coordinates and size represent where the screen should be drawn with respect to the window</returns>
        /// <remarks>Note, the coordinate system of the window is (0,0) in the upper left corner with positive X right and positive Y down</remarks>
        public Rectangle CalculateDestinationRectangle()
        {
            int windowHeight = GraphicDevice.Viewport.Height;
            int windowWidth = GraphicDevice.Viewport.Width;

            int screenHeight = RenderTarget.Height;
            int screenWidth = RenderTarget.Width;

            // calculate aspect ratio
            float windowRatio = (float) windowWidth / windowHeight;
            float screenRatio = (float) screenWidth / screenHeight;

            int sx;
            int sy;
            int sw;
            int sh;

            // window is wider than screen
            if (windowRatio > screenRatio)
            {
                sh = windowHeight;
                sw = (int)(windowHeight * screenRatio);
                sy = 0;
                sx = (windowWidth - sw) / 2;
            }
            // screen is wider than window
            else
            {
                sh = (int)(windowWidth / screenRatio);
                sw = windowWidth;
                sx = 0;
                sy = (windowHeight - sh) / 2;
            }


            // return rectangle
            return new Rectangle(sx, sy, sw, sh);
        }


        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            RenderTarget.Dispose();
            _isDisposed = true;
        }
    }
}
