# STRIKORA cup brackets and league seasons

## Knockout cup
Use CupBracketGenerator.TryCreate with a list of unique club IDs. It generates the opening round and assigns byes when the entrant count is not a power of two. Record each played tie with RecordResult; tied scores are rejected until extra time or penalties have resolved the winner. Call TryAdvance when all ties in the current round have qualified clubs.

The cup bracket is a serializable runtime data model. A persistent save adapter and bracket UI still need to be connected.

## League season
Create a CompetitionSeason asset, add club entries and call RecordLeagueResult for completed fixtures. GetRankedTable returns standings ordered by points, goal difference, then goals scored.

Fixture de-duplication, schedule-to-result automation, season archive UI, and persistence remain outstanding.
