# STRIKORA team and lineup setup

- Create team assets with Create > STRIKORA > Team.
- Add AthleteProfile assets to each team's roster.
- Create formations with Create > STRIKORA > Formation.
- Set normalized player positions from -1 to 1. Example football 4-3-3 uses 11 points; basketball uses 5.
- Add TeamSelection and TeamLineup components to the match scene.
- Connect the selected TeamDefinition and FormationDefinition, then call SpawnLineup.
- Add separate football and basketball formations; do not reuse football positions for basketball.
- Team crests and kits must be original or licensed.
- This code provides selection and spawning foundations only; menus, substitutions, tactical AI and full rules still require integration and testing.
