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
    public float VelocityX { get; set; } = 4;
    public float VelocityY { get; set; } = -4;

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
}
