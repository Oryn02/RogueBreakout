using System;
using System.Collections.Generic;
using System.Text;

namespace RogueBreakout
{
    /// <summary>
    /// Base class for anything in the game with a position. Abstract, so it's never created on its own.
    /// X and Y are the object's position.
    /// Each child decides whether that's its centre or its corner
    /// </summary>
    public abstract class GameObject
    {
        public float X { get; set; }
        public float Y { get; set; }
    }
}
