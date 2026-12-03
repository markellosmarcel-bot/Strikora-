# Career squad and knockout competitions

## Transfers and contracts
CareerTransferMarket supports signing athletes using local virtual currency, renewing contracts, and releasing players. Contract length is recorded in seasons. The transfer fee and signing bonus are fictional in-game values and have no cash value. A real transfer UI, player scouting catalogue, wage system and season-expiry processing remain to be built.

## Athlete development
CareerAthleteDevelopment stores appearances, goals, assists and development points for athletes signed to the career squad. Points can be spent to increase a career-only overall bonus. It does not alter shared AthleteProfile assets.

## Knockout tournament progression
TournamentProgression creates the next round after every current-round fixture has been completed with a winner. It rejects duplicate rounds and odd winner counts rather than silently assigning a bye. Extra-time/penalty resolution and tournament bracket UI remain outstanding.
