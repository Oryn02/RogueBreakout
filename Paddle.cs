using System;
using System.Collections.Generic;
using System.Text;

namespace RogueBreakout
{
    /// <summary>
    /// The player-controlled paddle at the bottom of the screen.
    /// It follows the player's finger/mouse horizontally and bounces the ball back up.
    /// </summary>
    public class Paddle : RectangleObject
    {

        /// <summary>
        /// Creates the paddle at a starting position and size.
        /// </summary>
        /// <param name="startX">Starting X position (left edge).</param>
        /// <param name="startY">Starting Y position (top edge).</param>
        /// <param name="width">Paddle width in pixels (default 100).</param>
        /// <param name="height">Paddle height in pixels (default 15).</param>
        public Paddle(float startX, float startY, float width = 100, float height = 15)
        {
            X = startX;
            Y = startY;
            Width = width;
            Height = height;
        }

        /// <summary>
        /// Centres the paddle under the player's finger/mouse,
        /// then calls KeepInBounds so it never hangs off the screen.
        /// </summary>
        /// <param name="fingerX">X position of the finger/mouse on the game screen.</param>
        /// <param name="screenWidth">Width of the play area (the right-hand edge).</param>
        public void MoveTo(float fingerX, float screenWidth)
        {
            X = fingerX - Width / 2;
            KeepInBounds(screenWidth);
        }

        /// <summary>
        /// Keeps the paddle fully on screen by pushing it back in
        /// if it's hanging off the left or right edge.
        /// </summary>
        /// <param name="screenWidth">Width of the play area (the right-hand edge).</param>
        public void KeepInBounds(float screenWidth)
        {
            if (X < 0)
            {
                X = 0;
            }

            if ((X + Width) > screenWidth)
            {
                X = screenWidth - Width;
            }
        }

    }
}
