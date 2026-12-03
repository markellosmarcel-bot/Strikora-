# Match duration selection

STRIKORA offers three pre-match choices for both football and basketball:

- **10 minutes total**
- **15 minutes total**
- **30 minutes total**

The selected value is saved locally and remembered for the next match.

## Football
The selected total duration is divided equally into two halves. For example, a 10-minute match runs 5 minutes per half.

## Basketball
The selected total duration is divided equally into four periods. For example, a 10-minute match runs 2 minutes 30 seconds per quarter.

## UI wiring
Add a `MatchDurationSelector` component to the pre-match settings screen and connect the 10, 15 and 30 minute buttons to `Select10()`, `Select15()` and `Select30()`. On the sport's match-flow component, the same selection is exposed through `SetMatchDurationMinutes(int)` before starting the match.

These are real-time durations using Unity's game delta time. Pausing the match pauses the game clock. Final UI layout and in-game validation are still required.
