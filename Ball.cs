namespace RogueBreakout;

/// <summary>
/// Represents the ball - where it is, how big it is
/// and how fast it moves each frame
/// </summary>
public class Ball
{
    public float X { get; set; } 
    public float Y { get; set; }

    public float Radius { get; set; } = 10;

    //Pixels moved per tick. Negative Y = moving up (Y grows downward).
    //These need setters because collisions will flip them later.
    public float VelocityX { get; set; } = 8;
    public float VelocityY { get; set; } = -8;

    /// <summary>
    /// Creates a ball at a starting position.
    /// </summary>
    public Ball(float startX, float startY)
    {
        X = startX;
        Y = startY;
    }

    /// <summary>
    /// Moves the ball one step by adding its velocity to its position.
    /// Called once per game tick.
    /// </summary>
    public void Move()
    {
        X += VelocityX;
        Y += VelocityY;
    }

    /// <summary>
    /// Checks to see if the ball is outside the playable area
    /// and adjusts velocity to move it back into the area.
    /// Forces the direction rather than flipping it, so the ball can't get stuck inside a wall.
    /// </summary>
    /// <param name="width">Right hand side of the play area (x position of the right wall)</param>
    /// <param name="height">Bottom of the play area (Y position of the Bottom wall)</param>
    public void BounceOffWalls(float width, float height)
    {
        if (X - Radius <= 0)
            VelocityX = Math.Abs(VelocityX);
        else if (X + Radius >= width)
            VelocityX = -Math.Abs(VelocityX);

        if (Y - Radius <= 0)
            VelocityY = Math.Abs(VelocityY);
        else if (Y + Radius >= height)
            VelocityY = -Math.Abs(VelocityY);
    }

    public void BounceOffPaddle(Paddle paddle)
    {
        if (Y + Radius >= paddle.Y                  // 1. the ball's bottom reached the paddle's top
            && X >= paddle.X                        // 2a. past the paddle's left end
            && X <= paddle.X + paddle.Width         // 2b. before the paddle's right end
            && VelocityY > 0                        // 3. moving down (not already bouncing up)
            && Y - Radius <= paddle.Y + paddle.Height)                       
        {
            VelocityY = -Math.Abs(VelocityY);       // send it back UP
        }
    }
}
