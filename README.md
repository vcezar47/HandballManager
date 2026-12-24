# Handball Manager <img src="HandballManager/Assets/gamelogo/colorpng.png" height="30">

A handball management game for Android, women's and men's, live on Google Play. You run a club:
squad, tactics, transfers, contracts, money and the arena it plays in. Every other club in
twenty-four countries plays its own season around you, with three European competitions for the
women and three for the men, and your own matches are played live on a 2D court.

Built solo, end to end: the world simulation, the 2D match engine, the app, the server, the test
suite, the data collection and the store release.

[**Google Play**](https://play.google.com/store/apps/details?id=com.handballmanager.mobile) ·
[Changelog](CHANGELOG.md) ·
[Releases (APK)](../../releases) ·
[Engineering notes](#engineering-notes) ·
[The 2D engine's source](engine2d/) ·
[Code samples](samples/) ·
[Privacy policy](https://vcezar47.github.io/HandballManager/privacy-policy.html)

The current version is **6.2.1** (December 2026). Google Play always has the newest one; the APKs
under Releases can be older.

> The game is closed source. This repository holds the builds, the write-ups, the full source of
> the 2D match engine to read in [`engine2d/`](engine2d/), and two MIT-licensed extracts in
> [`samples/`](samples/). **The complete source is available to reviewers on request**: get in
> touch through the email on the Google Play listing.

<p align="center">
  <img src="docs/media/match-goal.gif" width="900" alt="A European League night on the 2D court: Viborg HK build an attack and score against CSM Corona Brașov">
  <br>
  <sub>A European League night on the 2D court, at normal speed: every player is an agent deciding ten times a second. Recorded in 4.0; matches now have a TV-style scoreboard.</sub>
</p>

<table>
<tr>
<td align="center" width="33%"><img src="docs/media/home-european.jpg" width="260" alt="A Champions League week: the whole app in the competition's colours"><br><sub>A Champions League week: the whole app in the competition's colours</sub></td>
<td align="center" width="33%"><img src="docs/media/european.jpg" width="260" alt="The EHF Men's Champions League groups"><br><sub>The EHF Men's Champions League groups</sub></td>
<td align="center" width="33%"><img src="docs/media/coefficients.jpg" width="260" alt="EHF coefficient rankings deciding each country's places"><br><sub>EHF coefficient rankings deciding each country's places</sub></td>
</tr>
<tr>
<td align="center" width="33%"><img src="docs/media/arena.jpg" width="260" alt="Your arena, stand by stand, with a new tier being built"><br><sub>Your arena, stand by stand, with a new tier being built</sub></td>
<td align="center" width="33%"><img src="docs/media/ticket-prices.jpg" width="260" alt="Ticket prices, and what they do to the crowd"><br><sub>Ticket prices, and what they do to the crowd</sub></td>
<td align="center" width="33%"><img src="docs/media/club-tab.jpg" width="260" alt="The Club tab: everything there is to run"><br><sub>The Club tab: everything there is to run</sub></td>
</tr>
<tr>
<td align="center" width="33%"><img src="docs/media/league-picker.jpg" width="260" alt="Women's and men's leagues to start a career in"><br><sub>Women's and men's leagues to start a career in</sub></td>
<td align="center" width="33%"><img src="docs/media/club-picker.jpg" width="260" alt="Every club with its hall, standing and honours"><br><sub>Every club with its hall, standing and honours</sub></td>
<td align="center" width="33%"><img src="docs/media/club.jpg" width="260" alt="Club page: reputation, form and home arena"><br><sub>Club page: reputation, form and home arena</sub></td>
</tr>
<tr>
<td align="center" width="33%"><img src="docs/media/squad.jpg" width="260" alt="The squad: ratings, condition, injuries"><br><sub>The squad: ratings, condition, injuries</sub></td>
<td align="center" width="33%"><img src="docs/media/match-report.jpg" width="260" alt="A match report with the player of the match"><br><sub>A match report with the player of the match</sub></td>
<td align="center" width="33%"><img src="docs/media/league-table.jpg" width="260" alt="League table with the European places marked"><br><sub>League table with the European places marked</sub></td>
</tr>
</table>

---

## The game

- **Women's and men's handball in one world.** Start with a women's club, a men's club or both, and
  move between them as a manager. The 2026/27 season has 553 clubs and almost 11,000 players; the
  women's game can also start in 2025/26.
- **Real formats.** Each league plays its own play-offs, split tables, cups and super cups, and the
  places in Europe follow each country's coefficient, which your results move.
- **Matches you can watch or skip.** On the 2D court you change tempo, attack, defence and
  aggression, make substitutions, call time-outs, pull the keeper for a seventh player and choose
  who takes the seven-metres. Watch at up to 32×, follow as text, or go straight to the result.
- **Your arena.** Add rows, a tier, family or premium seats, stand by stand; set the ticket prices;
  when the hall can grow no more, build a new one and name it.
- **Money with consequences.** Stars earn several times what an average player does and rich leagues
  pay far more than small ones. Sponsors pay bonuses for trophies, and a club too deep in debt goes
  into administration, which costs the manager the job.
- **Transfers that push back.** Clubs name their price and can refuse, and bigger clubs come for a
  manager who does well.
- **A career of your own.** Coaching licences, a wage, a board that grades you every month, the
  sack, a job market in every country, a trophy cabinet and 50 achievements.
- **The rest of the club.** Line-ups, training, scouting, youth intake, morale, injuries, contracts,
  facilities, sponsors and news.
- **Cloud saves, if you want them.** Off until you turn them on; then your three career slots follow
  you to another phone or tablet.
- **Two online modes, if you want them.** The Weekly Challenge and the monthly Country Battle draft
  ([how they work](#online-a-score-is-a-replay)). Everything else plays offline.

In English, French, German, Spanish, Romanian, Danish and Portuguese. Free with ads; a one-time
purchase removes them. The arenas and the realistic money are in careers started in 6.2 or later.

<details>
<summary>Twenty-four countries and their competitions, as named in the 2026/27 season</summary>

| | Country | Women | Men |
|---|---|---|---|
| <img src="HandballManager/Assets/flags/romania.png" height="14"> | Romania | Liga Florilor · Cupa României · Supercupa României | Liga Zimbrilor · Cupa României · Supercupa României |
| <img src="HandballManager/Assets/flags/hungary.png" height="14"> | Hungary | NB I · Magyar Kupa · Magyar Szuperkupa | NB I Férfi · Magyar Kupa · Magyar Szuperkupa |
| <img src="HandballManager/Assets/flags/france.png" height="14"> | France | Ligue Butagaz Énergie · Coupe de France | Starligue · Coupe de France · Trophée des Champions |
| <img src="HandballManager/Assets/flags/denmark.png" height="14"> | Denmark | Kvindeligaen · Landspokalturnering · Bambuni Supercup | Herreligaen · Landspokalturnering · Bambuni Supercup |
| <img src="HandballManager/Assets/flags/norway.png" height="14"> | Norway | Elkjøp-ligaen · Norgesmesterskapet | Elkjøp-ligaen · Norgesmesterskapet |
| <img src="HandballManager/Assets/flags/germany.png" height="14"> | Germany | 1. Bundesliga Frauen · DHB-Pokal · DHB Supercup | Handball-Bundesliga · DHB-Pokal · DHB Supercup |
| <img src="HandballManager/Assets/flags/slovenia.png" height="14"> | Slovenia | 1. SRL – ženske · Pokal Slovenije · Superpokal Slovenije | Liga NLB · Pokal Slovenije · Superpokal Slovenije |
| <img src="HandballManager/Assets/flags/croatia.png" height="14"> | Croatia | 1. HRL Žene · Hrvatski kup | Paket24 Premijer liga · Hrvatski kup |
| <img src="HandballManager/Assets/flags/montenegro.png" height="14"> | Montenegro | Prva liga (Ž) · Kup Crne Gore | SBbet Prva liga · Kup Crne Gore · Superkup Crne Gore |
| <img src="HandballManager/Assets/flags/sweden.png" height="14"> | Sweden | Handbollsligan · Svenska Cupen | Handbollsligan · Svenska Cupen |
| <img src="HandballManager/Assets/flags/turkey.png" height="14"> | Türkiye | Kadınlar Süper Lig · Kadınlar Kupası · Kadınlar Cumhurbaşkanlığı Kupası | Erkekler Süper Lig · Erkekler Türkiye Kupası · Erkekler Cumhurbaşkanlığı Kupası |
| <img src="HandballManager/Assets/flags/poland.png" height="14"> | Poland | LOTTO Superliga Kobiet · Puchar Polski · Superpuchar Polski | LOTTO Superliga · Puchar Polski · Superpuchar Polski |
| <img src="HandballManager/Assets/flags/czechia.png" height="14"> | Czechia | Doprastav liga, then a Czech title play-off · Český pohár žen | Chance Extraliga · Český pohár mužů |
| <img src="HandballManager/Assets/flags/slovakia.png" height="14"> | Slovakia | Doprastav liga, then a Slovak title play-off · Slovenský pohár žien | Handball Extraliga · Slovenský pohár |
| <img src="HandballManager/Assets/flags/spain.png" height="14"> | Spain | Liga Guerreras Iberdrola · Copa de la Reina · Supercopa de España | Liga ASOBAL · Copa del Rey |
| <img src="HandballManager/Assets/flags/switzerland.png" height="14"> | Switzerland | Swiss Premium League 1 · Mobiliar Handball Cup | Quickline Handball League · Mobiliar Handball Cup |
| <img src="HandballManager/Assets/flags/serbia.png" height="14"> | Serbia | ARKUS liga · Kup Srbije · Superkup Srbije | ARKUS liga · Kup Srbije · Superkup Srbije |
| <img src="HandballManager/Assets/flags/austria.png" height="14"> | Austria | WHA Meisterliga · ÖHB Cup · WHA Supercup | HLA Meisterliga · ÖHB Cup · HLA Supercup |
| <img src="HandballManager/Assets/flags/macedonia.png" height="14"> | North Macedonia | Super Ženska Liga · Kup na Makedonija | Super Maška Liga · Kup na Makedonija · Super Kup na Makedonija |
| <img src="HandballManager/Assets/flags/portugal.png" height="14"> | Portugal | Campeonato Betclic Feminino · Taça de Portugal · Supertaça Feminina | Campeonato Betclic Masculino · Taça de Portugal · Supertaça Masculina |
| <img src="HandballManager/Assets/flags/greece.png" height="14"> | Greece | A1 Women · Greek Cup · Greek Super Cup | Handball Premier · Greek Cup · Greek Super Cup |
| <img src="HandballManager/Assets/flags/netherlands.png" height="14"> | Netherlands | Super Handball League Women · Landelijke Beker · Handbal SuperCup | — |
| <img src="HandballManager/Assets/flags/iceland.png" height="14"> | Iceland | Olís deild kvenna · Powerade bikarinn · Meistarakeppni HSÍ | Olís deild karla · Powerade bikarinn · Meistarakeppni HSÍ |
| <img src="HandballManager/Assets/flags/bosnia.png" height="14"> | Bosnia and Herzegovina | — | Premijer liga BiH · Kup Bosne i Hercegovine |
| <img src="HandballManager/Assets/flags/europe.png" height="14"> | Europe | EHF Women's Champions League · European League · European Cup | EHF Men's Champions League · European League · European Cup |

A women's career started in 2025/26 keeps that season's names. It has no Hungarian or Slovenian super
cup, and Spain's returns in its second season.

</details>

## Stack

| | |
|---|---|
| Language / runtime | C#, .NET 10 |
| Mobile | .NET MAUI (Android, API 24+) |
| Persistence | EF Core 9 over SQLite, `SQLitePCLRaw` bundled for Android |
| Server | ASP.NET Core over one SQLite file, with Google sign-in |
| Play services | Google Play Games achievements, AdMob, Play Billing |
| UI pattern | MVVM, `CommunityToolkit.Mvvm` source generators |
| Localisation | Seven languages; English text is the key into embedded JSON tables, held complete by a test |
| Tests | xUnit |

## Shape of the codebase

| Project | Lines | Files | What it is |
|---|---:|---:|---|
| `HandballManager.Core` | 94,300 | 269 | Simulation, the 2D match engine, persistence, the replay checks, and **every view model**. References no UI framework. |
| `HandballManager.Mobile` | 31,400 | 223 | .NET MAUI app: views, the 2D court renderer, session plumbing, Android packaging |
| `HandballManager.Server` | 3,700 | 16 | Accounts, profiles, cloud saves, the challenge and battle APIs, and the workers that replay what phones upload |
| `HandballManager.Tests` | 35,900 | 162 | xUnit; about 2,500 test cases, many of them full-season integration runs |
| `HandballManager.Server.Tests` | 1,300 | 7 | The server's 31 tests |
| `HandballManager` | 14,300 | 91 | The original Windows desktop app (WPF). Discontinued; the game is mobile only |

Counted at 6.2, without generated database migrations on the server.

Core has 32 tables. Putting the view models there rather than in the front end is the decision the
whole project rests on: the desktop app became a mobile port without the model layer being touched,
and the tests press the same buttons the player does, with no screen. The trade-offs are in
[Architecture](docs/architecture.md).

## The simulation

The world advances one day at a time. On any date the engine plays every fixture in every
competition, ages and trains up to 11,000 players, runs the AI transfer market, pays wages, sells
tickets, and writes the news and statistics behind all of it.

Four problems that took the most work:

- **Competition shape is data, not code paths.** Twenty-four countries do not play the same game
  administratively. In 2025/26 Montenegro's eight clubs met three times, and Slovenia's thirteen
  met once, one club idle every round, then split into two groups carrying points down by
  finishing position. Türkiye splits and carries each club's points in full, so a group table where a club
  that won nine of twelve finishes second is correct. Poland pays three points a win and settles
  every drawn match with a shoot-out that leaves the scoreline a draw; Portugal pays a point for a
  defeat, and splits its table carrying half of everyone's points, rounded up.
- **The default failure mode is silence.** An eleven-club league generates no fixtures rather
  than throwing. A competition with no prize-money tier pays nothing to anyone, forever. A country
  with no youth name pool quietly produces Romanian teenagers. Most of the work on each new
  country goes into turning that class of bug into a test that fails loudly instead.
- **European qualification has to stay exact.** Three competitions, each with its own
  three-season coefficient ranking, however those rankings move and however many countries exist.
  (That is the women's Champions League. The men's has twenty-four places: ten guaranteed to the
  top ten countries' champions, the European League's holders, five outside upgrades and up to
  three more per top-ten country by club reputation, and its coefficients screen shows the
  places as a projection from today's reputations rather than a fixed table.)
  The Champions League is sixteen: nine guaranteed places, an incentive place for the European
  League's leading country, and upgrades walked back down the ranking. The European League takes
  banded places (four, three, two or one by rank) into a field of 28 to 52, and the field size
  alone decides who plays Round 2, who enters at Round 3 and who goes straight to the groups. The
  EHF European Cup gives each country what is left of four places after the other two, tops up to
  thirty-two down its own ranking, and fills a short round with lucky losers. Written as rules
  rather than lookup tables, which is why the totals hold when a country is added. The original
  two-competition allocator is in [`samples/`](samples/EuropeanPlaceAllocator.cs) with its tests.
- **A save is more than what is stored in it.** Careers run for dozens of hours, and may live
  on one phone only, so every release has to open every older save untouched. New columns are the obvious risk; the
  subtle one is what is *rebuilt* on load. League rounds carry no date — the calendar is recomputed
  each session and moves rounds off European weekends onto Wednesdays the cup has not claimed — so
  when 3.5 replaced six countries' group-stage cups with their real knockout formats, changing the
  cup's dates would have silently moved unplayed league rounds in seasons already underway. Old
  draws finish on the old path and the old calendar, held there by a test against a snapshot of the
  previous release's output, taken before the change was written. 4.0 did the same again for
  Europe: 253 calendars snapshotted before the European League's qualifying rounds and the European
  Cup moved any date.

## The 2D match engine

<p align="center">
  <img src="docs/media/match-seven-metre.gif" width="720" alt="A seven-metre is awarded; the manager picks the taker from a list ranked by penalty ability, and the throw goes in">
  <br>
  <sub>A seven-metre stops the match to ask who takes it, ranked by the attribute that decides it.</sub>
</p>

<table>
<tr>
<td align="center" width="50%"><img src="docs/media/match-court.jpg" alt="A Romanian super cup semi-final under the competition's own scoreboard, with ratings and energy beside the court"><br><sub>A men's super cup semi-final under its own scoreboard</sub></td>
<td align="center" width="50%"><img src="docs/media/match-tactics.jpg" alt="The tactics drawer open over the court during a match"><br><sub>Tactics from the bench, applied from the next attack (4.0 screen)</sub></td>
</tr>
</table>

Since 4.0 the player's own matches are played on a 2D court by an agent-based physics engine. Every
player is an agent that perceives, decides and moves ten times a second: movement from pace,
acceleration, agility and stamina; shots as geometry, with the release point, the aim error from
finishing and composure under pressure, blocks by arms actually in the path, and a keeper's reach
against the ball's flight time; passes that can be intercepted or fumbled; and referees applying
the rules to what happens rather than rolling for it. The carrier prices shooting, passing,
driving and holding in goals; defences play 6-0, 5-1, 3-2-1 or man-marking. The other bench is
an AI coach that reads the score and the clock.

The hard part was not making it move but making it agree with the rest of the game. Every other
match in the world is still simulated by the statistical engine — a season is thousands of them —
so a watched match and a simulated one have to produce the same handball. The physics engine was
calibrated over hundreds of matches to the statistical one, then both were re-anchored to real
women's handball: about 57 goals a match, nine-metre shots going in about two times in five,
keepers saving a third of what reaches them, and the same home-points share at every gap in squad
strength. It only matched that curve once each match had its own day form; without it, the
stronger side won too reliably. The anchors are pinned by a test that fails when a tuning change
drifts them. Since 6.0 a second test does the same for the men's game, one league at a time: it
plays each men's league's seed and holds its goals a match, margin, home-win share, home
edge in goals and the spread of club goal differences to that league's real figures.

The engine's full source — about 10,800 lines, the simulation, the court renderer and its tests —
is in [`engine2d/`](engine2d/), with a reading guide.

## Online: a score is a replay

There are two competitions between players. In the **Weekly Challenge** everyone takes the same club
from the same starting world to the same deadline, Monday to Saturday, with three attempts; the
club can be a women's or a men's one. In the **Country Battle**, once a month, you draft sixteen
players for your country from dealt cards, at least seven of them its own, and take them on a tour
of six matches; a country scores the average of its three best managers. Women's and men's editions
take turns from January 2027.

A leaderboard is only worth something if a score cannot be typed in, so the phone never reports
one. It uploads the log of every decision it made, and the server plays the run again from the same
world and the same seed. The score is the replay's; the phone's own figure is a preview.

That needs the game to be deterministic across machines, which it was not:

- **Every die from one seed.** Each service used to keep its own clock-seeded `Random`. They all
  draw from `GameRng` now, with a stream per purpose and per game day, so one extra roll anywhere
  (a screen that draws a number, an extra scouting report) cannot shift the dice anywhere else,
  and a run resumed after the app was closed picks up the same day's streams.
- **The same bits on every device.** A determinism probe, a fixed piece of work hashed to short
  codes, showed an Android phone and a Windows PC playing the same game statistically but not bit
  for bit. `MathF`'s sine, cosine, exponential, logarithm and arctangent call the platform's C
  library, which differs in the last bit, and `Vector2.Lerp` rounded differently from a plain
  blend on 42% of inputs on one PC. The 2D engine is chaotic, so one last-bit difference becomes a
  different match. The simulation now uses `DetMath`, built from nothing but `+ - * /`, `Floor`,
  `Sqrt` and `ScaleB`, and `Vec`, which writes vector arithmetic out one operation at a time; a
  test pins the probe's hash.
- **Bench decisions as data.** Everything the manager does during a live match goes through one
  method, `PhysicsMatch.Apply`, which stamps it with the tick it happened on. The same setup, seed
  and inputs play the same match again, frame for frame.

Replays run in child processes, because the game keeps static state, and the server builds each
edition's world itself; phones download it and check its SHA-256. Runs also outlive app updates:
every opening records the version of the rules it played by (`GameLogic.Version`), and the server
keeps a copy of itself for each version, so an update that changes the simulation does not reject
runs started before it. A disputed run can be replayed on demand with a list of findings. The
ones we have looked into were mostly faults on our side, not cheating: a save that failed on the
phone, or a budget change the log had missed.

Cloud saves (6.2) are separate from all that: a copy of the career file, off by default, one per
slot. If two devices both changed the same career the game asks which to keep, or keeps both, and a
career saved by a newer version of the app is not opened by an older one.

## Performance

Simulating a day is the hot path, and it degraded over a career rather than being slow up front —
the more interesting kind of problem. `SimulationProfiler` (in the test project, inert unless
`HM_PROFILE=1`) times each phase of a day against a database with real mileage on it.

| | before | after |
|---|---:|---:|
| 400 simulated days | 449.8 s | 166.1 s |
| avg day, first 20 | 947 ms | 322 ms |
| avg day, last 20 | 1,276 ms | 355 ms |
| EF-tracked entities by June | 161,372 | 11,805 |

The causes were an EF change tracker that never released finished match rows, so every save
walked a graph that grew all season, and player training running daily across every player in the
world instead of weekly. Later passes found `DetectChanges` costing 23.7 ms per call — against
1.37 ms for a squad load — and four callers saving unconditionally on days with nothing to save.

Two plausible hypotheses measured *negative* and were dropped: indexing the match table (noise),
and storing less match detail for other countries' games (~7%, inside run-to-run variance — the
cost is deciding what happened, not writing it down). Full write-up:
[Making a career fast](docs/performance.md).

5.0 halved a plain day again, from 1.18 s to 0.60 s headless: the end-of-day cleanup ran ten full
change-tracker scans where one does, the AI market saved after every transfer, the injury pass
scanned twice for nothing, and facility completions were saved every day.

## Testing

About 2,500 xUnit test cases, deliberately weighted towards integration:

- **Season-completion tests** hand the player a random club, play a whole season through the real
  view-model commands, then assert that *nothing anywhere in the world* is left unplayed. It
  exists because the world-simulation loop once looked only for the player's own supercup,
  leaving two other countries' finals unplayed all season with no error anywhere.
- **Seed-data tests** enumerate the embedded club data and check squad shape, position-correct
  attribute blocks, present crests and arena photos, prize tiers for every competition, real head
  coaches, and that nothing seeded narrates a season the player is about to play.
- **Fixture-clash tests** prove, without simulating anything, that no competition can schedule a
  knockout tie onto a date its own league already uses.
- **Balance-report tests** produce the cross-league comparison described below.
- **Compatibility tests** open a deliberately old-schema save through the paths that read it before
  upgrading it, and hold a season still playing an old cup format, or the old European formats, to
  the calendar the previous release produced, day for day.
- **Engine tests** play the 2D engine headless: determinism for a seed, knockouts that always
  produce a winner, the calibration anchors, and the match screen's view model at 32× — the court
  never shows a result before it happens.
- **Replay tests** play a challenge run and a battle career through Home as a player taps them,
  replay the logs, and compare the two saves table by table, row by row; a forged log has to be
  caught, and a third run on another seed has to come out different, or the comparison is not
  seeing anything.

The regression tests added for the bugs players reported against 3.4 were each run with their fix
switched off first, to see them fail, before being kept.

The full suite plays many seasons of a multi-country world and takes hours, which is its own
design constraint: the 1,400 seed-data cases run in under half a minute for the iteration loop.

## Data

The 2026/27 world has 553 clubs and 10,988 players with squads, birthdates, positions, shirt
numbers, heights and head coaches: 258 women's clubs with 5,052 players and 295 men's clubs with
5,936. The women's 2025/26 world has 252 clubs and 4,827 players. They come from the national
federations and leagues plus the EHF. The women's and the men's game cover twenty-three countries
each: the Netherlands is women's only, Bosnia and Herzegovina men's only. What no source publishes
is estimated. Very little of it was offered as a download; most came out of undocumented JSON behind
Angular and Vue front ends, JavaScript object literals that are not quite JSON, and base64 PDF match
reports.

The men's clubs were then re-levelled on real 2026/27 European results and, where the season has
produced them, league tables.

Fetching it is the easy half. Federation sites drift to the current season while each
world is pinned to one; one public table was two seasons stale with nothing on the page saying so;
one federation registers a goalkeeper born in 2015 with eleven appearances; one reigning champion
enters its league with an under-18 side and fields its internationals only in the final. Where
positions are unpublished, shot-zone distributions classify them at 100% — but only where zone
data exists, since on goals and shots alone the best classifier managed 45% against a 35%
baseline. Full write-up: [Building a world from federation data](docs/data-pipeline.md).

## Balance

Leagues rated country by country over several months have no agreed scale between them,
and a domestic table cannot measure one league against another. Cross-border European matches are
the only instrument, so the European competitions doubled as the tooling for the balance problem:
five seasons with transfers off, cross-border results only, targets set on the raw attribute
scale. The countries added since were pitched the same way before they shipped:
squad strength set between two existing leagues, then checked on simulated seasons of
cross-border results.

The most useful result was negative — between two runs *with no rating change at all*, one league
went from three different champions to the same club winning five from five. Five seasons cannot
resolve a title race, and a clean sweep is not evidence of a broken league.
[Levelling twelve leagues](docs/balance-calibration.md).

## Engineering notes

- [**One core, thin heads**](docs/architecture.md) — the project split, why the view models live
  in Core, `EnsureCreated` versus migrations and what that costs forever, and the re-entrancy rule
  a shared `DbContext` imposes.
- [**Making a career fast**](docs/performance.md) — profiling a simulated day, the fixes worth
  2.7x, and two well-reasoned hypotheses that measured as noise.
- [**Building a world from federation data**](docs/data-pipeline.md) — sourcing the first 2,698 of the players,
  the four ways the data lies, and the validation suite that rejects it.
- [**Levelling twelve leagues**](docs/balance-calibration.md) — measuring leagues against each
  other, and how many seasons it takes before a result means anything.

## Code samples

The 2D match engine is published in full, to read, in [`engine2d/`](engine2d/).

Two pieces of the simulation, extracted with their tests and MIT licensed — [`samples/`](samples/):

- [`RoundRobinScheduler`](samples/RoundRobinScheduler.cs) — a season's fixture list for any number
  of clubs and any number of meetings, with byes where the division is odd
- [`EuropeanPlaceAllocator`](samples/EuropeanPlaceAllocator.cs) — splitting 16 and 32 European
  entries between countries by coefficient ranking (the two-competition version, before 4.0)

## License & copyright

**© 2026 Vieru-Potecu Cezar-Mihai. All rights reserved.** No redistribution, no commercial use;
all rights to the match engine, simulation logic and branding are reserved. The `engine2d/`
directory is published to read, not to reuse — see [engine2d/LICENSE](engine2d/LICENSE). The
`samples/` directory is MIT licensed — see [samples/LICENSE](samples/LICENSE).

## Disclaimer

Handball Manager is a fan-made project and is not affiliated with, endorsed by or connected to
the EHF, any national handball federation or league, or any club or player represented in it.
