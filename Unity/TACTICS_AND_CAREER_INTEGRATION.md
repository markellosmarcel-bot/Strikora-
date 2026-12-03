# Team tactics and career result integration

## Team tactics
Create a Tactical Instructions asset from **Assets > Create > STRIKORA > Team Tactics**. Configure pressing, attacking style, pressure distance, defensive line, width and movement intensity. Add TeamTacticsController to the team root, assign the profile, ball target and defensive anchor. Runtime profile changes can be made with SetTactics.

The current SimpleTeamAI uses pressure distance, press-ball and movement intensity. Defensive-line and width values are stored for later formation-positioning logic and are not yet applied to player positioning.

## Career result recording
Add MatchCareerRecorder to the match root with MatchScoreboard and either football or basketball match-flow component. Configure sport and virtual match rewards. Football results are recorded when the match reaches Finished. Basketball wins/losses are recorded when its fourth period ends; a tied basketball score is deliberately not recorded until an overtime or winner-resolution flow is implemented.

Rewards are local virtual currency only. They are not cash and cannot be withdrawn.
