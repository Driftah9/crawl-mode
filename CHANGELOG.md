# Changelog

Newest first. The script header keeps only the recent entries.

## 0.20.0

Raised ends give way. Once a raised end wheel touches while driving, it rises and softens, keeping a light touch, until the next set in is down on that side. Two raised sets do this in turn. Not while tipping or past `maxTilt`. Not run in game yet

## 0.19.0

Raised ends. Wheel sets at the front or back that sit higher than the rest (`raisedStep`, 0.5 m) are held fully down so they touch first, then share the load. While they hang they no longer count as a dip or a crest, no longer hold up the tank sequence, and no longer turn off belly detection. `raisedStep=0` turns it off. Rovers with level wheels work as in 0.18.0. Not run in game yet

## 0.18.0

Roll assist, while crawl is on. When the rover rolls sideways and every wheel on the rising side is off the ground, the gyros push it back to the angle the ground had, then let go. Off: rollAssist=false. Wheels work as in 0.17.0

## 0.17.0

Log only, the driving is unchanged. New "gyro" lines: how many are on, how many on override, what you ask of them, how fast the rover really turns. New "steer" lines: A/D keys, the measured angle of the steering wheels, sideways slide. Long logs carry on into the Custom Data of any block with [crawl log] in its name, 60000 characters each. The start is always kept

## 0.16.4

Recompiling fills in and updates Custom Data by itself: missing settings are added, and a setting still at its old default moves to the new one. Values you changed are kept, and so is a log below the --- line. New defaults: maxTilt 30 (20 stopped all raising on steep ground), dipRaise 2.2, dipDrop -1.6, testSeconds 180

## 0.16.3

Removed the "wheels" command. Compile and "crawl on" scan by themselves, and "snap" shows every wheel's settings and damage

## 0.16.2

"crawl on" says what changed since the last look: "Wheels: had 40, now 38 (2 gone)". A suspension that has lost its wheel counts as gone

## 0.16.1

On compile the readout lists the wheels it found: sizes, how many drive, how many are bumpers, and any type that still needs "calibrate". "crawl on" shows the heights it saved to go back to

## 0.16.0

All wheel sizes, large and small grid, mixed. Height range is read from each suspension; raise limits, speeds and sag thresholds scale with it. "calibrate" (parked, crawl off) measures where each new wheel type hangs. Crawl refuses to start with an unmeasured type (large 3x3 needs none). Wheels with propulsion off or power 0 are bumpers: they take half a share so the driving wheels get the ground. Propulsion and power are never changed

## 0.15.0

Crawl no longer sets the speed limit. The driver's Speed Limit stands, and the drop to a crawl speed on tipping is gone. "speedLimitKmh" and "testSpeedKmh" are kept in Custom Data but have no effect. Direction comes only from the W/S keys of the seat being driven. Rolling never changes it, so the last key holds until you press the other one. Input is read from whichever seat is under control, not only the main cockpit. Tipping margin scales with rover width.

## 0.14.0

Outriggers (wheels set wider than the main rows) are found from the layout. When the wheels inside them hang, they rise and soften until those touch. On a side slope the downhill ones stay firm. They no longer count as sets in the tank sequence. Rovers without outriggers behave as before

## 0.13.2

FIXED: one light end while driving is no longer taken for a crest. That pushed the raised front wheels back down in the middle of a climb. Readout has a reach column: how much lower each tyre can touch than the shortest one (mounting height and wheel size)

## 0.13.1

Tank shape starts as soon as a whole set of wheels loses the ground, and stays until nearly every wheel is down again. Log shows wheel power, friction and an estimate of thrust against the slope

## 0.13.0

FIXED: no longer lowers the speed limit when grip is poor. The game cuts all drive above the limit, so that killed momentum uphill. Tank track: the leading set stays firm and rises first, and only goes soft once it is fully raised; then the next set follows. Parked on a steep slope it leaves the wheels alone

## 0.12.0

Dips: only the leading set softens and rises; the next set stays down and firm to catch the ground, then the one after, and so on. Follows the throttle, so it keeps working when the rover barely moves. Allowed to sink further while bridging, as long as the belly is clear

## 0.11.0

FIXED: load is strength SQUARED x sag. Every earlier version judged stiff wheels too light and soft wheels too heavy, and v0.10.0 could report high-centring that wasn't there. Overloaded wheels are now softened, leading end first, so the next set of wheels can reach the ground

## 0.10.0

High-centre detection: when the wheels stop carrying the full weight the belly is on the ground, so it lifts instead of lowering; strength rises on wheels that are squashed too far while driving

## 0.9.2

plain "go" is now a 90 second run at 5 km/h; wheels always return gently over 6 seconds; pitch, roll, bounce and a run summary in the log

## 0.9.1

crawl off while moving: slower return to normal, and the speed limit rises gradually instead of jumping

## 0.9.0

Each wheel gets its own load target from where the weight really sits, so balancing no longer adds lean on slopes or in turns; tipping warning; slows down when few wheels grip or it is close to tipping

## 0.8.0

Aims for evenly shared load instead of the most contacts; strength control; DRIVE plan while moving; lowers less on a crest; speed and distance in the log

## 0.7.3

go accepts settings for that one test, e.g. go maxRaise=0.8 (0.7.2 was withdrawn: test settings stayed active after the test)

## 0.7.1

Stops seeking sooner when wheels are being lost; eases back to the best position instead of jumping

## 0.7.0

go command: timed test that logs, crawls, restores and stops by itself; optional scripted wheel steps

## 0.6.0

Fixed: seeking stopped early once one wheel hit maxRaise; contact must last about a second before it counts as a gain; log skips small mass changes, adds loaded count and a final readout

## 0.5.0

log command: records sag, offset, mass and plan changes over time

## 0.4.0

Balancing: moves wheels during crawl to get more of them loaded; sag measured from a fixed hang point instead of the lowest wheel

## 0.3.1

Version number in the header and on the PB screen

## 0.3.0

Wheels identified by position from the main cockpit; damaged-wheel flag

## 0.2.0

diag and snap commands; readout sized to the screen

## 0.1.0

crawl on/off, saved settings, speed limit, gradual restore
