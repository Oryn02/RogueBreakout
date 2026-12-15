# Debug Log

## Paddle moved to half the mouse position
**Date:** 15 Dec 2026

**Problem:** The paddle always ended up at half the mouse position.

**How I found it:** Logged fingerX and paddleX, which showed a consistent halving. Then searched every MoveTo call.

**Cause:** A leftover `/ 2` from copy-pasting the start-up code.

**Lesson:** Measure before guessing, and check what's passed *into* a method, not just the method itself.

## Ball went straight through the paddle
**Date:** 15 Dec 2026

**Problem:** After writing BounceOffPaddle, the ball still passed through the paddle.

**How I found it:** Checked the game loop and saw the method was never called.

**Cause:** Wrote the method but forgot to call it in OnGameTick.

**Lesson:** A method does nothing until something calls it. Check the call site, not just the method.