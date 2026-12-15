namespace RogueBreakout;

/// <summary>
/// Represents the ball - where it is, how big it is
/// and how fast it moves per second
/// </summary>
public class Ball : GameObject
{
    public float Radius { get; set; } = 10;

    /// <summary> Horizontal speed in pixels per second.</summary>
    public float VelocityX { get; set; } = 240f;

    /// <summary> Vertical speed in pixels per second. Negative = moving up.</summary>
    public float VelocityY { get; set; } = -240f;

    /// <summary>
    /// Creates a ball at a starting position.
    /// </summary>
    public Ball(float startX, float startY)
    {
        X = startX;
        Y = startY;
    }

    /// <summary>
    /// Moves the ball based on its speed and how much time has passed.
    /// Speed is in pixels per second, so it's multiplied by dt to get
    /// how far to move this tick. Called once per game tick.
    /// </summary>
    /// <param name="dt">Seconds since the last tick (capped at 0.05).
    /// Bigger dt means a bigger jump, so the ball always moves at the same real speed.</param>
    public void Move(float dt)
    {
        X += VelocityX * dt;
        Y += VelocityY * dt;
    }

    /// <summary>
    /// Checks to see if the ball is outside the playable area
    /// and adjusts velocity to move it back into the area.
    /// Forces the direction rather than flipping it, so the ball can't get stuck inside a wall.
    /// </summary>
    /// <param name="width">Right hand side of the play area (x position of the right wall)</param>
    public void BounceOffWalls(float width)
    {
        if (X - Radius <= 0)
            VelocityX = Math.Abs(VelocityX);
        else if (X + Radius >= width)
            VelocityX = -Math.Abs(VelocityX);

        if (Y - Radius <= 0)
            VelocityY = Math.Abs(VelocityY);
    }

    /// <summary>
    /// Bounces the ball back up if it hits the top of the paddle while moving down.
    /// Forces the direction upward rather than flipping it, so the ball can't get stuck inside the paddle.
    /// </summary>
    /// <param name="paddle">The paddle to check the ball against.</param>
    public void BounceOffPaddle(Paddle paddle)
    {
        if (Y + Radius >= paddle.Y                      // 1. the ball's bottom reached the paddle's top
            && X >= paddle.X                            // 2a. past the paddle's left end
            && X <= paddle.X + paddle.Width             // 2b. before the paddle's right end
            && VelocityY > 0                            // 3. moving down (not already bouncing up)
            && Y - Radius <= paddle.Y + paddle.Height)  // 4. not already below the paddle (missed it)                      
        {
            VelocityY = -Math.Abs(VelocityY);           // send it back UP
        }
    }

    public bool HasFallenOff(float screenHeight)
    {
        if (Y - Radius >= screenHeight)
        {
            return true;
        }

        return false;
    }

    public void Reset(float startX, float startY)
    {
        X = startX;
        Y = startY;
        VelocityY = -Math.Abs(VelocityY);
    }
}
