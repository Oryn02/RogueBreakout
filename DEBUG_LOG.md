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

## "PAUSED" text only showed sometimes
**Date:** 21 Dec 2026

**Problem:** The PAUSED text only appeared on every second or third click of the pause button.

**How I found it:** Clicked pause repeatedly and saw the game always stopped, but the text didn't always show. So the pause worked and the drawing didn't.

**Cause:** Pausing stops the timer, and the timer is what redraws the screen.

**Fix:** Called GameView.Invalidate() after changing IsPaused.

**Lesson:** Changing a value doesn't change the screen. Something has to redraw it.

## GAME OVER text wrapped and off centre on Android
**Date:** 22 Dec 2026

**Problem:** The text looked fine on Windows but split over two lines on the Android emulator.

**How I found it:** Ran the game on a Pixel 7 emulator and lost on purpose.

**Cause:** DrawString was only given a point, not a width to centre the text in.

**Fix:** Gave it a box as wide as the screen, and made the font smaller on narrow screens.

**Lesson:** Test on every platform. Working on one doesn't mean it works on the other.

## Crash when pressing Menu after game over
**Date:** 22 Dec 2026

**Problem:** The game crashed when leaving the end screen.

**How I found it:** The debugger stopped on DrawString and showed the width and height were both 0.

**Cause:** The page was redrawn at size 0 while closing, which made the font size 0.

**Fix:** Draw() now returns early if the width or height is 0.

**Lesson:** Check the actual values when it crashes. They usually point to the cause.