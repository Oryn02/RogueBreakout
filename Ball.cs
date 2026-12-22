namespace RogueBreakout;

/// <summary>
/// Represents the ball - where it is, how big it is
/// and how fast it moves per second
/// </summary>
public class Ball : GameObject
{
    /// <summary>
    /// The ball's total speed in pixels per second, the same at every angle.
    /// Set from the player's settings, and goes up each level.
    /// </summary>
    public float BallSpeed { get; set; } = 450f;
    /// <summary>The ball's size, from its centre to its edge.</summary>
    public float Radius { get; set; } = 10;

    /// <summary> Horizontal speed in pixels per second.</summary>
    public float VelocityX { get; set; } = 240f;

    /// <summary> Vertical speed in pixels per second. Negative = moving up.</summary>
    public float VelocityY { get; set; } = -240f;

    /// <summary>
    /// Creates a ball at a starting position.
    /// </summary>
    /// /// <param name="startX">Starting X position (the ball's centre).</param>
    /// <param name="startY">Starting Y position (the ball's centre).</param>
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
    /// <returns>True if the ball hit the paddle, otherwise false.</returns>
    public bool BounceOffPaddle(Paddle paddle)
    {
        if (Y + Radius >= paddle.Y                      // 1. the ball's bottom reached the paddle's top
            && X >= paddle.X                            // 2a. past the paddle's left end
            && X <= paddle.X + paddle.Width             // 2b. before the paddle's right end
            && VelocityY > 0                            // 3. moving down (not already bouncing up)
            && Y - Radius <= paddle.Y + paddle.Height)  // 4. not already below the paddle (missed it)                      
        {
            float paddleCentre = paddle.X + paddle.Width / 2;
            float offset = (X - paddleCentre) / (paddle.Width / 2);              // -1 = left edge, 0 = centre, +1 = right edge
            VelocityX = offset * BallSpeed * 0.75f;                              // sideways part (max 75% so it's never too flat)
            VelocityY = -MathF.Sqrt(BallSpeed * BallSpeed - VelocityX * VelocityX); // upward part: whatever's left, so total speed stays the same
            return true;
        }
        return false;
    }

    /// <summary>
    /// Checks if the ball has fallen completely off the bottom of the screen.
    /// Uses the top of the ball (Y - Radius), so it only counts once the whole ball is gone.
    /// </summary>
    /// <param name="screenHeight">Height of the play area (Y position of the bottom edge).</param>
    /// <returns>True if the ball is fully below the screen, otherwise false.</returns>
    public bool HasFallenOff(float screenHeight)
    {
        return Y - Radius >= screenHeight;
    }

    /// <summary>
    /// Moves the ball to a new position and makes sure it's heading upward.
    /// Used after losing a life to relaunch the ball above the paddle.
    /// </summary>
    /// <param name="startX">X position to reset to (the ball's centre).</param>
    /// <param name="startY">Y position to reset to (the ball's centre).</param>

    public void Reset(float startX, float startY)
    {
        X = startX;
        Y = startY;
        VelocityY = -Math.Abs(VelocityY);
    }

    /// <summary>
    /// Checks if the ball is overlapping a brick, using AABB (box) collision.
    /// The ball is treated as a square hitbox around its circle, and it only counts
    /// as touching if it overlaps the brick both horizontally and vertically.
    /// </summary>
    /// <param name="brick">The brick to check against.</param>
    /// <returns>True if the ball and brick overlap, otherwise false.</returns>
    public bool IsTouching(Brick brick)
    {
        return X + Radius > brick.X 
               && X - Radius < brick.X + brick.Width
               && Y + Radius > brick.Y 
               && Y - Radius < brick.Y + brick.Height;
    }

    /// <summary>
    /// Bounces the ball off a brick it's touching, in the right direction.
    /// Works out how far the ball overlaps the brick from each side. The smallest overlap
    /// shows which side it came in from: a side hit flips VelocityX, a top/bottom hit flips VelocityY.
    /// </summary>
    /// <param name="brick">The brick the ball has hit.</param>
    public void BounceOffBrick(Brick brick)
    {
        float overlapLeft = (X + Radius) - brick.X;                   // ball's right edge past the brick's left
        float overlapRight = (brick.X + brick.Width) - (X - Radius);   // brick's right past the ball's left edge
        float overlapTop = (Y + Radius) - brick.Y;                   // ball's bottom past the brick's top
        float overlapBottom = (brick.Y + brick.Height) - (Y - Radius);  // brick's bottom past the ball's top

        float smallestX = MathF.Min(overlapLeft, overlapRight);    // how far in from the nearest side
        float smallestY = MathF.Min(overlapTop, overlapBottom);    // how far in from the top or bottom

        if (smallestX < smallestY)
        {
            VelocityX = -VelocityX;   // hit a side → bounce left/right
        }
        else
        {
            VelocityY = -VelocityY;   // hit the top/bottom → bounce up/down
        }
    }
}
