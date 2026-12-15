using System;
using System.Collections.Generic;
using System.Text;

namespace RogueBreakout
{
    public class GameState
    {
        public int Lives { get; set; } = 3;
        public int Score { get; set; } = 0;
        public int Level { get; set; } = 1;
        public bool IsGameOver { get; set; } = false;

        public Ball GameBall { get; } = new Ball(200, 400);
        public Paddle GamePaddle { get; } = new Paddle(0, 0);


    }
}
