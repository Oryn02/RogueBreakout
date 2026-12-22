namespace RogueBreakout
{
    /// <summary>
    /// A single breakable brick. Inherits its position and size from RectangleObject.
    /// </summary>
    public class Brick : RectangleObject
    {
        /// <summary>How many more hits the brick can take before it breaks.</summary>
        public int HitsLeft { get; set; } = 1;

        /// <summary>Score the player gets for breaking this brick.</summary>
        public int Points { get; set; } = 10;

        /// <summary>The brick's row colour.</summary>
        public Color BrickColor { get; set; } = Colors.Orange;

        /// <summary>
        /// The colour to draw. Silver while the brick needs more than one hit,
        /// then its row colour when it's on its last hit.
        /// </summary>
        public Color DisplayColor => HitsLeft > 1 ? Colors.Silver : BrickColor;

        /// <summary>
        /// Creates a brick at a position and size.
        /// </summary>
        /// <param name="startX">X position (left edge).</param>
        /// <param name="startY">Y position (top edge).</param>
        /// <param name="width">Brick width in pixels (default 100).</param>
        /// <param name="height">Brick height in pixels (default 40).</param>
        public Brick(float startX, float startY, float width = 100, float height = 40)
        {
            X = startX;
            Y = startY;
            Width = width;
            Height = height;
        }
    }
}
