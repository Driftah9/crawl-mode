# Crawl Mode

> ⚠️ **Development phase.** This project is still in active development and changes often. It is not a complete product. Expect rough edges, untested features, and behaviour that shifts between versions. Test on a copy of your save before relying on it.

A Space Engineers Programmable Block script that helps a wheeled rover keep its grip on rough ground. While it is on, it keeps adjusting the **height** and **strength** of every wheel suspension so that as many wheels as possible carry weight. Turn it off and every wheel eases back to the settings it had before.

- **Script:** [`crawl_mode.cs`](crawl_mode.cs) (current: v0.20.0)
- **Changes:** [`CHANGELOG.md`](CHANGELOG.md)
- **Mods required:** none

![Underside of the 40 wheel test rover](images/rover_underside_40_wheels.png)

## What this is

A Space Engineers rover that gets stuck on steep or rough ground loses grip on most of its wheels, so it can't climb or it slides back. This script works the suspension of every wheel to put the weight back on as many of them as possible. It doesn't drive the rover and doesn't touch speed, power or propulsion. You still steer and set the speed yourself.

> 🚧 **WIP.** Work in progress. The rollover assist and the wheel-type calibration have not been run in a real game yet. Expect changes between versions, and test on a copy of your save first.

## What it does

- **Shares the weight:** raises, lowers, softens or stiffens each wheel so a few wheels don't do all the work.
- **Bridges dips:** the leading set of wheels rises first, then the next one follows, like the front of a tank track.
- **Handles outriggers:** wheels set wider than the rest give way when they hold the inner wheels off the ground.
- **Notices a grounded belly:** when the wheels stop carrying the full weight, it lifts the rover instead of lowering it.
- **Catches rollovers:** if a whole side lifts off while the rover rolls sideways, it borrows one gyro on override to push it back, then lets go. Needs working gyros, none of them already on override.
- **Leaves the driving to you:** it never changes propulsion, power or the speed limit.

Wheels are found by their position from the main cockpit, never by name, so there is nothing to rename. It is written for any number of wheels, and for mixed sizes on large or small grid.

## Setup

1. Set **Main Cockpit** on the cockpit that faces forward.
2. Paste all of `crawl_mode.cs` into a Programmable Block and compile. The screen lists the wheels it found.
3. If it asks for it, park on level ground and run `calibrate`. Large grid 3x3 wheels don't need this.
4. Run `crawl on` when the going gets rough, and `crawl off` when you are clear. You can turn it off while moving.

## Commands

Use these as the block's Run argument, or put them on a toolbar.

| Command | What it does |
|---|---|
| `crawl on` / `crawl off` / `crawl` | Turn it on, off, or toggle |
| `calibrate` | Parked, crawl off: measures each new wheel type |
| `go` | Timed test: logs, crawls, restores and stops by itself (180 seconds) |
| `go 30 maxRaise=0.8` | The same for 30 seconds, with a setting changed for that test only |
| `diag` | Toggle the live readout without crawl |
| `snap` | Write the readout to Custom Data |
| `log` | Start or stop a log. Stopping writes it to Custom Data |
| (blank) | Refresh the readout, change nothing |

For long logs, put `[crawl log]` in the name of one or more spare blocks with empty Custom Data. The log carries on into them.

## Settings

Settings are in the block's Custom Data under `[crawl]` and are read on each `crawl on`. Compiling adds any that are missing and keeps the values you changed. The ones you are most likely to touch:

| Setting | Default | What it does |
|---|---|---|
| `maxRaise` | 0.6 | Most a wheel may be raised above its saved height, metres |
| `dipRaise` | 2.2 | The same limit while bridging a dip |
| `dipDrop` | -1.6 | How far the body may sink while bridging a dip |
| `maxStrength` / `minStrength` | 40 / 8 | Range the strength is kept in |
| `maxTilt` | 30 | Stops raising wheels past this tilt, degrees. Slope and side lean count together |
| `rollAssist` | true | Gyros catch a sideways rollover |
| `raisedStep` | 0.5 | End wheel sets sitting this many metres higher than the rest are held fully down to touch first, then give way so the next set can touch. 0 turns it off |
| `returnSeconds` | 6 | How long the wheels take to go back to normal |

The full list is in the comments at the top of the script. `speedLimitKmh`, `testSpeedKmh` and `slowestKmh` are left over from older versions and have no effect.

## Status

- **Driven in game:** versions up to v0.17.0, on one large grid rover with 3x3 wheels (32 wheels at first, now 40).
- **Not yet run in game:** the rollover assist (v0.18.0) and raised end wheels (v0.19.0, v0.20.0), which have only been simulated.
- **Not yet confirmed in game:** `calibrate`, and other or mixed wheel sizes.

**Known limits**
- On a climb steeper than `maxTilt` it stops raising wheels. Set a higher `maxTilt` for steep hills.
- It is made for crawling. At high speed the wheels can't be moved fast enough to follow the ground.

## Running the tests

The tests run the script against a mock of the game's API. They need bash and Mono.

```
bash tests/run_tests.sh
```

`tools/analyze_log.py` (Python 3) rebuilds the load per axle from a saved log.
