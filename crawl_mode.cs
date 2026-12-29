// CRAWL MODE  v0.20.0  (2026-12-29)
//
// Changelog (before 0.13.0: see the older versions)
//   0.20.0 Raised ends give way. Once one touches while driving, it rises and softens,
//          keeping a light touch, until the next set in is down on that side. Two
//          raised sets do this in turn. Not while tipping or past maxTilt
//   0.19.0 Raised ends. Wheel sets at the front or back that sit higher than the rest
//          (raisedStep, 0.5 m) are held fully down so they touch first, then share the
//          load. While they hang they no longer count as a dip or a crest, no longer
//          hold up the tank sequence, and no longer turn off belly detection
//   0.18.0 Roll assist, while crawl is on. When the rover rolls sideways and every wheel
//          on the rising side is off the ground, the gyros push it back to the angle the
//          ground had, then let go. Off: rollAssist=false. Wheels work as in 0.17.0
//   0.17.0 Log only, the driving is unchanged. New "gyro" lines: how many are on, how
//          many on override, what you ask of them, how fast the rover really turns.
//          New "steer" lines: A/D keys, the measured angle of the steering wheels,
//          sideways slide. Long logs carry on into the Custom Data of any block with
//          [crawl log] in its name, 60000 characters each. The start is always kept
//   0.16.4 Recompiling fills in and updates Custom Data by itself: missing settings are
//          added, and a setting still at its old default moves to the new one. Values
//          you changed are kept, and so is a log below the --- line.
//          New defaults: maxTilt 30 (20 stopped all raising on steep ground),
//          dipRaise 2.2, dipDrop -1.6, testSeconds 180
//   0.16.3 Removed the "wheels" command. Compile and "crawl on" scan by themselves,
//          and "snap" shows every wheel's settings and damage
//   0.16.2 "crawl on" says what changed since the last look: "Wheels: had 40, now 38
//          (2 gone)". A suspension that has lost its wheel counts as gone
//   0.16.1 On compile the readout lists the wheels it
//          found: sizes, how many drive, how many are bumpers, and any type that still
//          needs "calibrate". "crawl on" shows the heights it saved to go back to
//   0.16.0 All wheel sizes, large and small grid, mixed. Height range is read from each
//          suspension; raise limits, speeds and sag thresholds scale with it.
//          "calibrate" (parked, crawl off) measures where each new wheel type hangs.
//          Crawl refuses to start with an unmeasured type (large 3x3 needs none).
//          Wheels with propulsion off or power 0 are bumpers: they take half a share
//          so the driving wheels get the ground. Propulsion and power are never changed
//   0.15.0 Crawl no longer sets the speed limit. The driver's Speed Limit stands, and
//          the drop to a crawl speed on tipping is gone. "speedLimitKmh" and
//          "testSpeedKmh" are kept in Custom Data but have no effect.
//          Direction comes only from the W/S keys of the seat being driven. Rolling
//          never changes it, so the last key holds until you press the other one.
//          Input is read from whichever seat is under control, not only the main cockpit.
//          Tipping margin scales with rover width.
//   0.14.0 Outriggers (wheels set wider than the main rows) are found from the layout.
//          When the wheels inside them hang, they rise and soften until those touch.
//          On a side slope the downhill ones stay firm. They no longer count as sets
//          in the tank sequence. Rovers without outriggers behave as before
//   0.13.2 FIXED: one light end while driving is no longer taken for a crest. That
//          pushed the raised front wheels back down in the middle of a climb.
//          Readout has a reach column: how much lower each tyre can touch than
//          the shortest one (mounting height and wheel size)
//   0.13.1 Tank shape starts as soon as a whole set of wheels loses the ground,
//          and stays until nearly every wheel is down again. Log shows wheel power,
//          friction and an estimate of thrust against the slope
//   0.13.0 FIXED: no longer lowers the speed limit when grip is poor. The game
//          cuts all drive above the limit, so that killed momentum uphill.
//          Tank track: the leading set stays firm and rises first, and only goes
//          soft once it is fully raised; then the next set follows.
//          Parked on a steep slope it leaves the wheels alone
//
// Paste this whole file into a Programmable Block.
//
// Commands (PB "Run" argument):
//   go          timed test: log on, crawl on, wait, crawl off, log off
//               go 30 maxRaise=0.8 = 30 seconds, with that setting for this test
//               only. Also: returnSeconds, moveRate, maxTilt,
//               maxStrength, crestRaise, tipMargin, speedLimitKmh go again, or crawl off, ends it early
//   crawl on    save every wheel's settings, limit speed, start checking wheels
//   crawl off   ramp every wheel back to its saved settings, then go idle
//               (fine while driving: takes longer, speed limit rises gradually)
//   crawl       toggle
//   calibrate   parked, crawl off: lifts one wheel of each type to measure it
//   diag        toggle the live readout without crawl (also: diag on / diag off)
//   snap        write the current readout to Custom Data, below the --- line
//   log         start/stop recording changes (also: log on / log off); works with
//               crawl on or off. Stopping writes the log below the --- line.
//               For long logs put [crawl log] in the name of one or more spare blocks
//               with empty Custom Data. They are filled in order of name
//   (blank)     one-time readout, changes nothing
//
// Wheels are identified by where they are, never by name. Front is the way the
// main cockpit faces (set "Main Cockpit" on it, or name one in Custom Data).
//
// Log lines "gyro" and "steer":
//   gyro 5 on override 0   gyros working, and how many of them are on Override
//   input     what the driver asks of the gyros, % of full (strongest that second)
//   target    what the overridden gyros are set to, degrees per second
//   turning   what the rover really does, degrees per second
//   nose + = up, yaw + = right, roll + = right side down
//   steer     A or D key, then axle and measured wheel angle, + = pointing right
//             (3L and 3R apart when the two sides differ). Axles not listed: straight
//   slide     sideways speed, m/s, L or R
//
// Readout columns:
//   wheel   axle number counted from the front, then side and row:
//           1LO = axle 1, left, outer.  I = inner.  M = centred.
//           With 3+ wheels a side: 1L1 is outermost, counting inward.
//           ! after it = suspension is damaged or unfinished
//   pos     distance from the cockpit in metres: F/B = front/back, L/R = side
//   offset  the Height setting        drop  measured wheel position below its block
//   sag     how far the ground pushes the wheel up from where it would hang
//           (about 0 = hanging, higher = more load)
//   reach   metres lower this tyre can touch than the shortest one
//
// While crawl is on, wheel offsets and strengths are moved. The aim is to share
// the weight evenly. "spread" on the screen is how many evenly loaded wheels the
// current load is worth: 4 = four wheels do all the work.
//   SEEK     parked: lower the body to load more wheels, keep the best spread
//   STIFFEN  parked: raise strength on lightly loaded wheels, keep the best spread
//   RETURN   easing back to the best position found
//   HOLD     settled; watching for movement
//   DRIVE    moving: small constant corrections, no searching
// Load targets: weight is rarely centred, so equal load is not possible. The
// target is a flat plane through the measured loads: heavier end, higher target.
// It follows slopes and turns by itself.
// TIPPING: the load centre is within tipMargin metres of the edge of the wheels
// that touch. No wheel is raised until it is back inside.
// Strength: overloaded wheels go softer so the body settles onto more wheels, and
// lightly loaded ones go stiffer so they take more. While moving with few wheels
// down, the leading end softens fastest. Works both ways, forward and reverse.
//   LIFT     belly on the ground: all wheels fully down, strength up, until the
//            rover has moved clear
// "on wheels" is how much of the rover's weight the wheels carry. Near 100% is
// normal. Well below that, something else is holding the rover up.
// There is no belly sensor. maxRaise limits how far it lowers before contact.
//
// Settings are in this block's Custom Data and are read on each "crawl on".
// Compiling adds any that are missing. Delete a line and recompile to get its default.
//   settingsVersion  which defaults these settings have been updated to; leave it alone
//   balance       false = check wheels but never move them
//   maxRaise      most a wheel may be raised above its saved offset, metres
//   dipRaise      same limit while bridging a dip
//   crestRaise    same limit when the middle touches but an end axle hangs
//   maxStrength   most a wheel may be stiffened to 
//   minStrength   softest a wheel may be set to
//   lowestDrop    how far the body may sink: a wheel's "drop" stops here
//   dipDrop       same limit while bridging a dip
//   strengthRate  how fast strength changes, points per second
//   tipMargin     metres from the edge that counts as tipping
//   slowestKmh    speed limit while tipping (never applied when climbing)
//   loadPerMN     strength squared x sag per million newtons (22 = large grid
//                 3x3). 0 turns high-centre detection off
//   liftStrength  strength used to lift off
//   squashLimit   sag that makes strength rise while driving, metres
//   lowestOffset  furthest down a wheel may be pushed
//   returnSeconds how long the wheels take to go back to normal
//   moveRate      how fast offsets change, metres per second
//   maxTilt       stop raising wheels past this tilt (slope and lean together), degrees
//   rollAssist    true = gyros catch a sideways rollover while crawl is on
//   raisedStep    end sets sitting this much higher than the level wheels are "raised
//                 ends", metres. 0 = treat every set alike
//   logChange     smallest sag change worth logging, metres
//   testSeconds   how long "go" runs crawl for
//   testSpeedKmh  speed limit during "go"
//   goSteps       blank = "go" uses the balancing. Otherwise "go" does only these
//                 wheel changes: seconds wheel offset, separated by ;
//                 e.g. 5 8LO -1.20; 15 8LO -0.90; 15 7LO -1.00
//   hangPoint     drop + offset of a hanging wheel (-0.523 = large grid 3x3)

const string VERSION = "0.20.0";
const int SETTINGS = 1;          // raise by one, and add a step in UpdateSettings, when a default changes
const string CFG = "crawl";
const double AXLE_GAP = 1.0;    // metres; wheels closer than this front-to-back share an axle
const string SPEED_PROP = "Speed Limit";

const double LOADED = 0.012;     // sag above this = carrying weight
const double UNLOADED = 0.007;   // sag below this = hanging
const double MOVING = 0.3;       // m/s; parked rovers read up to about 0.1
const int SETTLE = 6;            // runs to wait after a change of plan (1 second)
const double WORSE = 0.85;       // give up a search when spread falls below this part of the best
const double STEEP = 12;         // degrees
const double FIRM = 0.4;         // sag a rising wheel is held to
const int SETS_LOST = 2;          // empty axles that mean a dip
const double DIP_DONE = 0.92;      // share of wheels down that ends it
const int DIP_RUNS = 6;           // for this many runs, so a bump doesn't count
const double WIDE = 1.2;         // this much wider than the usual row = outrigger
const double GIVE_ON = 0.8;      // share of inner wheels down: below this outriggers give way
const double GIVE_OFF = 0.9;     // and this ends it
const double SIDE_SLOPE = 8;     // degrees; downhill outriggers stay firm above this
const double BUMPER = 0.5;      // share of a driving wheel's load that a bumper takes
const float OUTER_SOFT = 5f;     // softest an outrigger may go
const double RAISED_DOWN = 1;     // m/s; how fast a raised end reaches back down
const double RAISED_GIVE = 0.5;   // m/s; how fast it rises to let the next set down
const double RAISED_TOUCH = 0.1;  // sag it keeps while giving way
const double FAIR = 1.5;         // a set counts once it carries this many average wheels
const int PATIENCE = 36;         // runs of seeking without a better spread (6 seconds)

enum Mode { Idle, Crawl, Restoring }
const double BELLY_WARN = 0.9;   // share of weight on the wheels: stop lowering
const double BELLY_ON = 0.78;    // high-centred
const double CLEAR_METRES = 10;  // travel before LIFT lets go

enum Plan { Seek, Return, Stiffen, Hold, Drive, Lift }

class Wheel
{
    public long Id;
    public IMyMotorSuspension Block;
    public float Height, Strength, Speed;     // saved originals
    public float FromHeight, FromStrength;    // values when the restore started
    public double Sag;                        // smoothed
    public bool Loaded, Ready;                // Ready = has a usable reading
    public float BestHeight, BestStrength;    // at the best position found
    public bool Drive = true;                  // false = bumper
    public float Min = -1.5f;                 // lowest offset this suspension allows
    public double Scale = 1, K = 1;           // height range and load factor against large 3x3
    public bool Raised, Known = true;         // on a raised end; its load factor is known
    public bool Outer, Give;                  // outrigger; letting the wheels inside it down
    public double X, Z, Target;               // side and back position; wanted load
    public double Load { get { return Loaded ? Sag * Block.Strength * Block.Strength * K : 0; } }
}

Mode mode = Mode.Idle;
float ramp = 0f;
bool diag = false;
Plan plan = Plan.Seek;
int loadedCount = 0, readyCount = 0, wait = 0, stale = 0, losing = 0, still = 0;
double spread = 0, bestSpread = 0, possible = 0, averageLoad = 0, margin = 0, centreX = 0, centreZ = 0;
bool tipping = false;
double onWheels = 1;
float mass = 0;
int massAge = 0, bellyRuns = 0;
readonly Dictionary<string, string> types = new Dictionary<string, string>();    // measured wheel types
readonly List<IMyMotorSuspension> probes = new List<IMyMotorSuspension>();       // waiting to be calibrated
int calTick = 0;
bool loadKnown = true;    // false: a loaded wheel has no load factor, so no belly detection
float calSaved = 0;
double calFirst = 0;
string calResult = "";
Vector3D liftPlace;
readonly List<Wheel> pool = new List<Wheel>(), outline = new List<Wheel>();
bool inDip = false;
int dipRuns = 0;
double reachLow = 0;
bool few = false, crest = false, stiffened = false;
readonly Dictionary<long, int> axleOf = new Dictionary<long, int>();
readonly HashSet<long> outer = new HashSet<long>();
readonly List<int> mainAxles = new List<int>();    // axles that are not just outriggers
readonly List<int> levelAxles = new List<int>();   // mainAxles without the raised ends
readonly HashSet<int> raised = new HashSet<int>();
double halfWidth = 15;
double reachBack = 0, middleX = 0;                 // how far fore and aft an outrigger looks; centre line
int gapAxle = 0;    // the longest stretch without wheels is behind this axle
string note = "";
string updated = "";    // what compiling changed in Custom Data

string cfgGroup = "";
string cfgController = "";
float cfgSpeed = 20f;
float cfgReturn = 6f;
bool cfgBalance = true;
bool cfgRoll = true;
float cfgRaised = 0.5f;
float cfgMaxRaise = 0.6f;
float cfgCrest = 0.2f;
float cfgTip = 2f;
float cfgLoadPerMN = 22f;
float cfgLift = 50f;
float cfgSoft = 8f;
float cfgFloor = -0.4f;
float cfgDipRaise = 2.2f;
float cfgDipFloor = -1.6f;
bool trying = false;    // the driver is on the throttle
double[] axleLoad = new double[1];
bool cfgLiftOld = false;
int heading = 0;    // 1 forward, -1 reverse, 0 stopped
float cfgSquash = 1.0f;
float cfgSlowest = 4f;
float cfgMaxStrength = 40f;
float cfgStrengthRate = 4f;
float cfgLowest = -1.5f;
float cfgRate = 0.06f;
float cfgMaxTilt = 30f;
float cfgHang = -0.523f;
float cfgLogChange = 0.003f;
float cfgGoSeconds = 180f;
float cfgGoSpeed = 5f;
string cfgGoSteps = "";

enum Go { None, Before, Running, After }
class GoStep { public float At, Offset; public string Wheel; public bool Done; }

const int GO_BEFORE = 18, GO_AFTER = 18;    // runs logged before and after crawl (3 seconds)
readonly List<GoStep> steps = new List<GoStep>();
Go go = Go.None;
int goTicks = 0;
readonly Dictionary<string, float> trial = new Dictionary<string, float>();     // this test only
readonly Dictionary<string, float> normal = new Dictionary<string, float>();    // values to go back to
float goLength = 60f;

class Track
{
    public double Sag, Start, Min, Max;
    public float Offset, Strength;
    public int Changes, Tick = -6;
}

const float LOG_MASS = 1000f;    // smallest mass change worth logging, kg
const string LOG_TAG = "[crawl log]";    // blocks with this in their name take the rest of a long log
const string LOG_HEAD = "CRAWL LOG ";
const int LOG_BLOCK = 60000;     // the game cuts Custom Data at 64000
// The log fills part 0 (this block), then the tagged blocks. Those parts are kept.
// Only the last part drops its oldest lines when full. Without tagged blocks this
// block holds both: half for the start, half for the end.
readonly List<IMyTerminalBlock> logBlocks = new List<IMyTerminalBlock>();
readonly StringBuilder logText = new StringBuilder();
readonly Queue<string> logLines = new Queue<string>();
string logFirst = "", logUsed = "", logSkipped = "", logGyros = "", logGyro = "", logSteer = "";
int logPart = 0, logRoom = 0, logCount = 0;
float logFrom = 0;
readonly List<IMyGyro> gyros = new List<IMyGyro>();
double inNose = 0, inYaw = 0, inRoll = 0, inSteer = 0, rateNose = 0, rateYaw = 0, rateRoll = 0;    // strongest this second

// Roll assist. One gyro on override is enough: the game then uses the force of all of them.
const double ROLL_START = 4;     // degrees per second with a whole side in the air
const double ROLL_FAST = 18;     // above this the game's own gyro braking is the stronger one,
                                 // and override would switch it off
const double ROLL_BACK = 12;     // how fast it is let down again, at most
const int ROLL_LIMIT = 120;      // runs (20 s) before it gives up
IMyGyro rollGyro;                // the one we borrowed, null = not acting
float rollPitch, rollYaw, rollRoll;    // its own settings
Vector3D groundUp;
bool groundKnown = false;
int rollRuns = 0, rollCalm = 0, rollCount = 0;
double rollWorst = 0;
int runGyro = 0, runOverride = 0, runLeft = 0, runRight = 0;    // ticks
readonly Dictionary<long, Track> tracks = new Dictionary<long, Track>();
bool logging = false;
int logTicks = 0, logSize = 0, logDropped = 0;
float logMass = 0, logStartMass = 0;
double runTilt = 0, runPitch = 0, runRoll = 0, runBounce = 0, runSpeed = 0, runSpread = 0, runLowSpread = 0, runMargin = 0, runPath = 0;
int runTicks = 0, runTipping = 0;
Vector3D runLast;
double lastAlong = 0;
string logState = "", logPlan = "", logStart = "";
Vector3D logPlace;

readonly List<Wheel> wheels = new List<Wheel>();
readonly List<IMyMotorSuspension> found = new List<IMyMotorSuspension>();
readonly List<IMyMotorSuspension> rows = new List<IMyMotorSuspension>();
readonly List<IMyShipController> controllers = new List<IMyShipController>();
readonly Dictionary<long, string> labels = new Dictionary<long, string>();
int axles = 0;
readonly List<string> sections = new List<string>();
readonly MyIni ini = new MyIni();
readonly StringBuilder sb = new StringBuilder();
IMyShipController controller;
IMyTextSurface screen;

HashSet<long> known = new HashSet<long>();    // wheels seen at the last look

public Program()
{
    screen = Me.GetSurface(0);
    screen.ContentType = ContentType.TEXT_AND_IMAGE;
    screen.Font = "Monospace";
    screen.TextPadding = 0f;

    LoadConfig();
    LoadState();

    if (mode == Mode.Restoring) BeginRestore();
    BuildRows();
    if (mode == Mode.Crawl) StartBalance();
    if (mode == Mode.Idle && note.Length == 0) note = Inventory();
    if (updated.Length > 0) note += (note.Length > 0 ? "\n" : "") + "Custom Data: " + updated;
    WheelChange();    // the baseline the next "crawl on" compares with
    SetUpdateRate();
    Show();
}

public void Save()
{
    StopCalibrate();
    SaveState();
}

public void Main(string argument, UpdateType source)
{
    if ((source & UpdateType.Update10) != 0)
    {
        if (probes.Count > 0) StepCalibrate();
        if (mode == Mode.Restoring) StepRestore();
        else if (mode == Mode.Crawl) StepCrawl();
        if (go != Go.None) StepGo();
        if (logging) StepLog();
        Show();
        return;
    }

    string command = argument.Trim().ToLower();
    if (command != "" && command != "snap" && !command.StartsWith("diag")) StopCalibrate();
    if (command == "go" || command.StartsWith("go "))
    {
        GoCommand(command.Substring(2).Trim());
        SetUpdateRate();
        Show();
        return;
    }

    switch (command)
    {
        case "calibrate": Calibrate(); break;
        case "crawl on": CrawlOn(); break;
        case "crawl off": CrawlOff(); break;
        case "crawl":
            if (mode == Mode.Crawl) CrawlOff(); else CrawlOn();
            break;
        case "diag": diag = !diag; note = ""; BuildRows(); break;
        case "diag on": diag = true; note = ""; BuildRows(); break;
        case "diag off": diag = false; note = ""; break;
        case "log": if (logging) LogOff(); else LogOn(); break;
        case "log on": LogOn(); break;
        case "log off": LogOff(); break;
        case "snap": BuildRows(); Snap(); break;
        case "": note = ""; BuildRows(); break;
        default: note = "Unknown command: " + argument; break;
    }
    SetUpdateRate();
    Show();
}

// ---------- commands ----------

void CrawlOn()
{
    if (mode == Mode.Crawl) { note = "Crawl is already on."; return; }

    LoadConfig();

    // Turned back on mid-restore: keep the originals we already hold.
    if (mode == Mode.Idle)
    {
        if (!FindWheels()) return;
        wheels.Clear();
        foreach (var b in found)
        {
            wheels.Add(new Wheel
            {
                Id = b.EntityId,
                Block = b,
                Height = b.Height,
                Strength = b.Strength,
                Speed = GetSpeed(b)
            });
        }
    }

    BuildRows();    // finds the controller
    foreach (var w in wheels)
        if (Usable(w) && w.Block.Top != null && !Measured(w.Block))
        {
            note = "Unmeasured wheel type " + TypeKey(w.Block) + ". Park and run: calibrate";
            if (mode == Mode.Idle) wheels.Clear();
            return;
        }

    mode = Mode.Crawl;
    SaveState();    // originals are stored before anything is changed

    BuildRows();
    StartBalance();
    note = WheelChange() + RaisedNote() + ". Saved height " + wheels.Min(w => w.Height).ToString("0.00") + " to " + wheels.Max(w => w.Height).ToString("0.00");
}

void CrawlOff()
{
    if (mode == Mode.Idle) { note = "Crawl is already off."; return; }
    if (mode == Mode.Restoring) return;
    RollRelease("");
    mode = Mode.Restoring;
    BeginRestore();
    SaveState();
}

// ---------- timed test ----------

void GoCommand(string seconds)
{
    if (go != Go.None) { CrawlOff(); if (go == Go.Before) EndGo(); note = "Test ended early."; return; }
    if (mode != Mode.Idle) { note = "Run crawl off first, then go."; return; }

    LoadConfig();
    goLength = cfgGoSeconds;
    trial.Clear();
    trial["speedlimitkmh"] = cfgGoSpeed;
    foreach (var word in seconds.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries))
    {
        var f = word.Split('=');
        float value;
        if (!float.TryParse(f[f.Length - 1], out value) || f.Length > 2 || value < 0)
        {
            trial.Clear();
            note = "Can't read: " + word + "   Use: go 60 maxRaise=0.8";
            return;
        }
        if (f.Length == 1) goLength = value;
        else if (IsTrialSetting(f[0])) trial[f[0]] = value;
        else { trial.Clear(); note = "Not a test setting: " + f[0]; return; }
    }
    goLength = Math.Max(5f, Math.Min(600f, goLength));
    if (!ReadSteps()) { trial.Clear(); return; }

    // Remember the normal values before anything can apply the test ones.
    foreach (var t in trial) normal[t.Key] = Setting(t.Key);
    ApplyTrial();

    logging = false;
    LogOn();
    if (!logging) { DropTrial(); return; }
    foreach (var t in trial) AddLog("test only: " + t.Key + "=" + t.Value);
    go = Go.Before;
    goTicks = 0;
}

bool IsTrialSetting(string name)
{
    return "|maxraise|returnseconds|moverate|maxtilt|maxstrength|crestraise|tipmargin|speedlimitkmh|".Contains("|" + name + "|");
}

float Setting(string name)
{
    switch (name)
    {
        case "maxraise": return cfgMaxRaise;
        case "returnseconds": return cfgReturn;
        case "moverate": return cfgRate;
        case "maxstrength": return cfgMaxStrength;
        case "crestraise": return cfgCrest;
        case "tipmargin": return cfgTip;
        case "speedlimitkmh": return cfgSpeed;
        default: return cfgMaxTilt;
    }
}

void SetSetting(string name, float value)
{
    switch (name)
    {
        case "maxraise": cfgMaxRaise = value; break;
        case "returnseconds": cfgReturn = value; break;
        case "moverate": cfgRate = Math.Max(0.01f, value); break;
        case "maxstrength": cfgMaxStrength = Math.Min(100f, value); break;
        case "crestraise": cfgCrest = value; break;
        case "tipmargin": cfgTip = value; break;
        case "speedlimitkmh": cfgSpeed = Math.Max(1f, value); break;
        default: cfgMaxTilt = value; break;
    }
}

// Memory only: Custom Data is never written with test values.
void ApplyTrial()
{
    foreach (var t in trial) SetSetting(t.Key, t.Value);
}

void DropTrial()
{
    foreach (var n in normal) SetSetting(n.Key, n.Value);
    normal.Clear();
    trial.Clear();
}

bool ReadSteps()
{
    steps.Clear();
    foreach (var part in cfgGoSteps.Split(';'))
    {
        if (part.Trim().Length == 0) continue;
        var f = part.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        var step = new GoStep();
        if (f.Length != 3 || !float.TryParse(f[0], out step.At) || !float.TryParse(f[2], out step.Offset))
        {
            note = "Bad goSteps entry: " + part.Trim();
            return false;
        }
        step.Wheel = f[1].ToUpper();
        steps.Add(step);
    }
    return true;
}

void StepGo()
{
    goTicks++;
    if (go == Go.Before && goTicks >= GO_BEFORE)
    {
        CrawlOn();
        goTicks = 0;
        if (mode != Mode.Crawl) { EndGo(); return; }
        go = Go.Running;
        SaveState();
    }
    else if (go == Go.Running && (mode != Mode.Crawl || goTicks >= goLength * 6f))
    {
        CrawlOff();
        go = Go.After;
        goTicks = 0;
    }
    else if (go == Go.After)
    {
        if (mode != Mode.Idle) goTicks = 0;
        else if (goTicks >= GO_AFTER) EndGo();
    }
}

void EndGo()
{
    go = Go.None;
    steps.Clear();
    DropTrial();
    LogOff();
    SaveState();
    SetUpdateRate();
}

// Scripted changes stay inside lowestOffset and maxRaise.
void RunSteps()
{
    foreach (var step in steps)
    {
        if (step.Done || goTicks < step.At * 6f) continue;
        step.Done = true;
        bool hit = false;
        foreach (var w in wheels)
        {
            if (!Usable(w) || Label(w.Block) != step.Wheel) continue;
            w.Block.Height = Math.Max(Lowest(w), Math.Min(w.Height + cfgMaxRaise, step.Offset));
            AddLog("step " + step.Wheel + " offset " + w.Block.Height.ToString("0.00"));
            hit = true;
        }
        if (!hit) AddLog("step " + step.Wheel + " NOT FOUND");
    }
}

// ---------- balancing ----------

void StartBalance()
{
    groundKnown = false;
    FindGyros();
    foreach (var w in wheels)
    {
        w.Ready = false;
        w.Loaded = false;
        if (w.Block == null) continue;
        w.Min = MinHeight(w.Block);
        w.Scale = (MaxHeight(w.Block) - w.Min) / 2.8;
        w.K = LoadFactor(w.Block);
        double h, k;
        w.Known = Standard(w.Block) || TypeData(w.Block, out h, out k) && k > 0;
    }
    few = crest = tipping = inDip = false;
    dipRuns = 0;
    heading = 0;
    onWheels = 1;
    massAge = bellyRuns = 0;
    SetPlan(Plan.Seek);
}

void SetPlan(Plan next)
{
    plan = next;
    wait = SETTLE;
    stale = losing = still = 0;
    if (next == Plan.Seek) { bestSpread = 0; stiffened = false; }
}

void StepCrawl()
{
    if (controller == null || !GridTerminalSystem.CanAccess(controller)) FindController();
    if (controller == null) { RollRelease(""); return; }

    ReadWheels();
    RollAssist();
    if (steps.Count > 0) { RunSteps(); return; }
    if (!cfgBalance || readyCount == 0) return;

    float step = cfgRate / 6f;    // Update10 = 6 runs per second

    // At speed the rover leaves the ground now and then, so only trust this when slow.
    bellyRuns = onWheels < BELLY_ON && controller.GetShipSpeed() < 3 ? bellyRuns + 1 : 0;
    if (plan != Plan.Lift && bellyRuns > 6)
    {
        SetPlan(Plan.Lift);
        liftPlace = controller.GetPosition();
    }
    if (plan == Plan.Lift)
    {
        Lift(step * 5);
        if (onWheels > BELLY_WARN && (controller.GetPosition() - liftPlace).Length() > CLEAR_METRES) SetPlan(Plan.Drive);
        return;
    }

    bool moving = controller.GetShipSpeed() > MOVING;
    float throttle = Seat().MoveIndicator.Z;    // negative = W (forward); only W/S set direction
    trying = Math.Abs(throttle) > 0.1f;
    if (trying) heading = throttle < 0 ? 1 : -1;
    if ((moving || trying) && plan != Plan.Drive) SetPlan(Plan.Drive);
    if (plan == Plan.Drive)
    {
        still = moving || trying ? 0 : still + 1;
        if (still > 30) SetPlan(Plan.Seek);
    }

    if (plan == Plan.Return) { Return(step * 3); return; }

    // A hanging wheel reaches down for the ground.
    foreach (var w in wheels)
        if (w.Ready && (!w.Loaded || w.Raised && Sag(w.Block) < UNLOADED * w.Scale) && w.Block.Height > Lowest(w))
            w.Block.Height = Math.Max(Lowest(w), w.Block.Height - (float)((w.Raised ? RAISED_DOWN / 6 : step * (plan == Plan.Drive ? 3 : 1)) * w.Scale));

    if (plan == Plan.Drive) { Drive(step * 2); return; }
    if (Tilt() > STEEP) return;    // parked on a steep slope: moving wheels could let it slide
    if (wait > 0) { wait--; return; }
    if (plan == Plan.Seek) Seek(step);
    else if (plan == Plan.Stiffen) Stiffen();
}

void ReadWheels()
{
    loadedCount = readyCount = 0;
    loadKnown = true;
    double total = 0, squares = 0, driven = 0;
    bool front = false, rear = false, middle = false;
    halfWidth = 0;
    if (axleLoad.Length != axles + 2) axleLoad = new double[axles + 2];
    for (int i = 0; i < axleLoad.Length; i++) axleLoad[i] = 0;
    foreach (var w in wheels)
    {
        if (!Usable(w) || !w.Block.IsFunctional || w.Block.Top == null)
        {
            w.Ready = false;
            w.Loaded = false;
            continue;
        }
        w.X = Along(w.Block, controller.WorldMatrix.Right);
        w.Z = -Along(w.Block, controller.WorldMatrix.Forward);
        halfWidth = Math.Max(halfWidth, Math.Abs(w.X));
        w.Drive = Drives(w.Block);
        double sag = Sag(w.Block);
        w.Sag = w.Ready ? w.Sag + (sag - w.Sag) * 0.4 : sag;
        w.Ready = true;
        if (w.Sag > LOADED * w.Scale) w.Loaded = true;
        else if (w.Sag < UNLOADED * w.Scale) w.Loaded = false;
        int axle;
        bool placed = axleOf.TryGetValue(w.Id, out axle);
        w.Raised = placed && raised.Contains(axle) && !outer.Contains(w.Id);
        if (!Idle(w)) readyCount++;    // a raised end in the air is normal
        if (!w.Loaded) continue;
        if (!w.Known) loadKnown = false;

        loadedCount++;
        total += w.Load;
        if (w.Drive) { driven += w.Load; squares += w.Load * w.Load; }
        if (!placed) continue;
        axleLoad[axle] += w.Load;
        if (levelAxles.Count > 0 && !outer.Contains(w.Id))
        {
            if (axle <= levelAxles[0]) front = true;
            else if (axle >= levelAxles[levelAxles.Count - 1]) rear = true;
        }
        if (axle == gapAxle || axle == gapAxle + 1) middle = true;
    }
    spread = squares > 0 ? driven * driven / squares : 0;
    // Driving: both ends must hang. One light end is normal on a climb.
    crest = axles > 2 && middle && (plan == Plan.Drive ? !front && !rear : !front || !rear);
    few = loadedCount < readyCount * (few ? 0.75 : 0.4);

    ReadBelly(total);
    averageLoad = loadedCount > 0 ? total / loadedCount : 0;
    int empty = 0;
    foreach (int a in levelAxles) if (a < axleLoad.Length && axleLoad[a] <= 0) empty++;
    dipRuns = empty >= SETS_LOST ? dipRuns + 1 : 0;
    if (dipRuns >= DIP_RUNS) inDip = true;
    else if (empty == 0 && loadedCount >= readyCount * DIP_DONE) inDip = false;

    centreX = centreZ = 0;
    if (total > 0)
        foreach (var w in wheels)
            if (w.Loaded) { centreX += w.Load * w.X / total; centreZ += w.Load * w.Z / total; }

    // The best spread these wheels could reach with the weight where it is.
    pool.Clear();
    foreach (var w in wheels) if (w.Ready && !Idle(w)) pool.Add(w);
    SetTargets(total);
    double sum = 0, sq = 0;
    foreach (var w in pool) { sum += w.Target; sq += w.Target * w.Target; }
    possible = sq > 0 ? sum * sum / sq : 0;

    pool.Clear();
    foreach (var w in wheels) if (w.Loaded) pool.Add(w);
    SetTargets(total);
    margin = Margin();
    tipping = loadedCount > 0 && margin < (tipping ? TipLimit() * 1.5 : TipLimit());
    // Bumpers ask for less, so they rise and soften and the driving wheels get the ground.
    if (margin >= TipLimit())
        foreach (var w in wheels)
            if (!w.Drive) w.Target *= BUMPER;
    ReadOutriggers();
    ReadRaised();
}

// Compares the load on the wheels with the rover's weight.
void ReadBelly(double total)
{
    if (cfgLoadPerMN <= 0 || !loadKnown) { onWheels = 1; return; }
    if (massAge-- <= 0) { mass = controller.CalculateShipMass().PhysicalMass; massAge = 6; }
    double g = Vector3D.Dot(controller.GetNaturalGravity(), controller.WorldMatrix.Down);
    double expected = mass * g / 1e6 * cfgLoadPerMN;
    if (expected <= 0.001) { onWheels = 1; return; }
    onWheels += (total / expected - onWheels) * 0.2;
}

// Spreads "total" over the wheels in the pool as evenly as possible while keeping
// its centre at centreX, centreZ: target = a + b*x + c*z.
void SetTargets(double total)
{
    int n = pool.Count;
    if (n == 0) return;
    double mx = 0, mz = 0, xx = 0, xz = 0, zz = 0;
    foreach (var w in pool) { mx += w.X / n; mz += w.Z / n; }
    foreach (var w in pool)
    {
        double x = w.X - mx, z = w.Z - mz;
        xx += x * x; xz += x * z; zz += z * z;
    }
    double cx = (centreX - mx) * total, cz = (centreZ - mz) * total, det = xx * zz - xz * xz, b = 0, c = 0;
    if (n > 3 && det > 1)
    {
        b = (cx * zz - cz * xz) / det;
        c = (cz * xx - cx * xz) / det;
    }
    double mean = total / n;
    foreach (var w in pool)
        w.Target = Math.Max(mean * 0.1, mean + b * (w.X - mx) + c * (w.Z - mz));
}

// Distance from the load centre to the edge of the area between loaded wheels.
double Margin()
{
    if (pool.Count < 3) return 0;
    pool.Sort((a, b) => a.X != b.X ? a.X.CompareTo(b.X) : a.Z.CompareTo(b.Z));

    // Outline of the loaded wheels (monotone chain).
    outline.Clear();
    for (int pass = 0; pass < 2; pass++)
    {
        int start = outline.Count;
        for (int i = 0; i < pool.Count; i++)
        {
            var w = pool[pass == 0 ? i : pool.Count - 1 - i];
            while (outline.Count >= start + 2 && Side(outline[outline.Count - 2], outline[outline.Count - 1], w.X, w.Z) <= 0.01)
                outline.RemoveAt(outline.Count - 1);
            outline.Add(w);
        }
        outline.RemoveAt(outline.Count - 1);
    }
    if (outline.Count < 3) return 0;

    double nearest = double.MaxValue;
    for (int i = 0; i < outline.Count; i++)
    {
        var a = outline[i];
        var b = outline[(i + 1) % outline.Count];
        double ex = b.X - a.X, ez = b.Z - a.Z, len = Math.Sqrt(ex * ex + ez * ez);
        if (len > 0.1) nearest = Math.Min(nearest, Side(a, b, centreX, centreZ) / len);
    }
    return Math.Max(0, nearest);
}

// Tipping margin for this rover. A margin is at most about half the track width, so narrow
// rovers get a smaller limit. Full size at 15 m half-width (the tuned rover).
double TipLimit() { return cfgTip * Math.Min(1.0, halfWidth / 15.0); }

double Side(Wheel a, Wheel b, double x, double z)
{
    return (b.X - a.X) * (z - a.Z) - (b.Z - a.Z) * (x - a.X);
}

// ---------- roll assist ----------

void RollAssist()
{
    if (!cfgRoll) { RollRelease(""); return; }
    var m = controller.WorldMatrix;
    Vector3D spin = controller.GetShipVelocities().AngularVelocity;
    double rate = Vector3D.Dot(spin, m.Forward) * 180 / Math.PI;    // + = right side going down
    bool left = false, right = false;
    foreach (var w in wheels)
        if (w.Ready && Math.Abs(w.X) > 1 && Sag(w.Block) > LOADED * w.Scale)    // not smoothed: this has to be quick
        { if (w.X < 0) left = true; else right = true; }

    if (rollGyro == null)
    {
        if (left && right)
        {
            // Remember how the ground lies while both sides stand on it.
            groundUp = groundKnown ? groundUp + (m.Up - groundUp) * 0.3 : m.Up;
            groundKnown = true;
            return;
        }
        if (!groundKnown || (rate > 0 ? left : right)) return;    // the rising side still touches
        Vector3D g = controller.GetNaturalGravity();
        double lean = Math.Asin(Clamp(Vector3D.Dot(g, m.Right) / Math.Max(0.01, g.Length()))) * 180 / Math.PI;
        if (Math.Abs(lean) < 10 || lean * rate <= 0) return;      // not falling over
        if (Math.Abs(rate) < (Math.Abs(OffGround()) > 5 ? 1 : ROLL_START)) return;
        if (!RollGrab()) return;
        AddRoll("ROLL ASSIST lean " + lean.ToString("0") + " rate " + rate.ToString("+0.0;-0.0"));
    }

    double off = OffGround();
    rollWorst = Math.Max(rollWorst, Math.Abs(off));
    rollRuns++;
    rollCalm = left && right && Math.Abs(rate) < 5 ? rollCalm + 1 : 0;
    if (rollCalm >= 3) { RollRelease("held"); return; }
    if (rollRuns > ROLL_LIMIT || !GridTerminalSystem.CanAccess(rollGyro) || !rollGyro.IsWorking)
    {
        groundKnown = false;    // not again before both sides have stood on the ground
        RollRelease("GAVE UP");
        return;
    }

    bool fast = rate * off <= 0 && Math.Abs(rate) > ROLL_FAST;    // still going over, quickly
    rollGyro.GyroOverride = !fast;
    if (fast) return;
    // Only the roll is changed; pitch and yaw keep turning as they do, so steering still works.
    double want = Math.Max(-ROLL_BACK, Math.Min(ROLL_BACK, off)) * Math.PI / 180;
    Vector3D turn = m.Right * Vector3D.Dot(spin, m.Right) + m.Up * Vector3D.Dot(spin, m.Up) + m.Forward * want;
    var b = rollGyro.WorldMatrix;
    rollGyro.Pitch = (float)-Vector3D.Dot(turn, b.Right);
    rollGyro.Yaw = (float)-Vector3D.Dot(turn, b.Up);
    rollGyro.Roll = (float)Vector3D.Dot(turn, b.Forward);
}

// Degrees to roll to lie along the ground again, + = right side down.
double OffGround()
{
    var m = controller.WorldMatrix;
    return Math.Atan2(Vector3D.Dot(groundUp, m.Right), Vector3D.Dot(groundUp, m.Up)) * 180 / Math.PI;
}

bool RollGrab()
{
    IMyGyro free = null;
    foreach (var g in gyros)
    {
        if (!GridTerminalSystem.CanAccess(g) || !g.IsWorking || g.CubeGrid != controller.CubeGrid) continue;
        if (g.GyroOverride) return false;    // someone else is steering the gyros
        if (g.GyroPower > 0) free = g;
    }
    if (free == null) return false;
    rollGyro = free;
    rollPitch = free.Pitch;
    rollYaw = free.Yaw;
    rollRoll = free.Roll;
    rollRuns = rollCalm = 0;
    rollWorst = 0;
    rollCount++;
    SaveState();    // a reload must be able to give the gyro back
    return true;
}

void RollRelease(string how)
{
    if (rollGyro == null) return;
    GyroBack(rollGyro);
    rollGyro = null;
    SaveState();
    if (how != "") AddRoll("ROLL ASSIST " + how + " after " + (rollRuns / 6f).ToString("0.0") + " s, furthest " + rollWorst.ToString("0") + " deg off the ground");
}

void GyroBack(IMyGyro g)
{
    if (!GridTerminalSystem.CanAccess(g)) return;
    g.GyroOverride = true;    // the game only takes these values while it is on
    g.Pitch = rollPitch;
    g.Yaw = rollYaw;
    g.Roll = rollRoll;
    g.GyroOverride = false;
}

void AddRoll(string line)
{
    note = line;
    if (logging) AddLog(line);
}

void Lift(float step)
{
    float change = 15f / 6f;
    foreach (var w in wheels)
    {
        if (!w.Ready) continue;
        if (w.Block.Height > Lowest(w)) w.Block.Height = Math.Max(Lowest(w), w.Block.Height - (float)(step * w.Scale));
        float goal = Math.Max(w.Strength, cfgLift);
        if (w.Block.Strength < goal) w.Block.Strength = Math.Min(goal, w.Block.Strength + change);
    }
}

float Top(Wheel w)
{
    if ((Tank() && !crest || w.Give) && plan == Plan.Drive) return w.Height + (float)(Math.Max(cfgDipRaise, cfgMaxRaise) * w.Scale);
    return w.Height + (float)((crest ? Math.Min(cfgCrest, cfgMaxRaise) : cfgMaxRaise) * w.Scale);
}

// Softer when overloaded, stiffer when it could take more.
void AdjustStrength()
{
    float change = cfgStrengthRate / 6f;
    foreach (var w in wheels)
    {
        if (!w.Ready) continue;
        float now = w.Block.Strength, want = now;
        float most = Math.Max(w.Strength, cfgMaxStrength), least = Math.Min(w.Strength, w.Give ? OUTER_SOFT : cfgSoft);
        if (!w.Loaded)
            want = now > w.Strength ? Math.Max(w.Strength, now - change) : Math.Min(w.Strength, now + change);
        else if (!w.Give && Sinking(w) && w.Block.Height < Top(w) - 0.01f)
            want = w.Sag > FIRM * w.Scale ? Math.Min(most, now + change * 2) : now;    // firm while it can still rise
        else if (w.Sag > cfgSquash * w.Scale)
            want = Math.Min(most, now + change * 4);
        else if (w.Load < Wanted(w) * 0.9 && w.Sag > 0.02 * w.Scale && !Sinking(w))
            want = Math.Min(most, now + change);
        else if ((w.Load > Wanted(w) * 1.1 || Sinking(w)) && CanSink(w) && w.Sag < cfgSquash * w.Scale * 0.9)
            want = Math.Max(least, now - change * (Sinking(w) ? 3 : 1));
        if (want != now) w.Block.Strength = want;
    }
}

// The body may settle here: not on its belly, not tipping, not too low already.
// A squashed wheel may still be raised, since that takes the squash out of it.
bool CanSink(Wheel w)
{
    return !tipping && onWheels > BELLY_WARN && Above(w, w.Give && plan == Plan.Drive ? cfgDipFloor : Floor());
}

// Is the wheel still above this drop limit? Limits are written for large 3x3 and scaled.
bool Above(Wheel w, float limit) { return Drop(w.Block) - HangOf(w.Block) > (limit - cfgHang) * w.Scale; }

float Floor() { return Tank() && plan == Plan.Drive ? cfgDipFloor : cfgFloor; }

// Bridging a dip: the leading set sinks until the set behind it carries a fair
// part, then both sink for the next one. The set being reached for stays down.
// A whole set in the air means a dip: hold the tank shape until nearly all wheels are down.
bool Tank() { return few || inDip; }

bool Driven(int axle)
{
    int a;
    foreach (var w in wheels)
        if (w.Drive && axleOf.TryGetValue(w.Id, out a) && a == axle) return true;
    return false;
}

bool Sinking(Wheel w)
{
    if (w.Outer || w.Raised) return w.Give && plan == Plan.Drive;
    int axle;
    if (!Tank() || plan != Plan.Drive || heading == 0 || !axleOf.TryGetValue(w.Id, out axle)) return false;
    int sets = levelAxles.Count, at = levelAxles.IndexOf(axle);
    if (at < 0) return false;
    int first = heading > 0 ? 0 : sets - 1, place = (at - first) * heading;
    if (place < 0 || place >= sets / 2) return false;    // leading half only
    for (int i = 0; i <= place; i++)
        if (Driven(levelAxles[first + i * heading]) && axleLoad[levelAxles[first + i * heading]] < FAIR * averageLoad) return false;    // this set is still reaching
    return true;
}

// Parked: plain average, the search keeps the best result. Moving: the wheel's target.
double Wanted(Wheel w) { return plan == Plan.Drive ? w.Target : averageLoad; }

// True once the search should end. Remembers the best position on the way.
bool SearchDone()
{
    if (spread > bestSpread + 0.05)
    {
        bestSpread = spread;
        stale = 0;
        foreach (var w in wheels)
            if (w.Ready) { w.BestHeight = w.Block.Height; w.BestStrength = w.Block.Strength; }
    }
    else stale++;
    losing = spread < bestSpread * WORSE ? losing + 1 : 0;
    return stale > PATIENCE || losing > 6;
}

void Stiffen()
{
    if (SearchDone()) { stiffened = true; SetPlan(Plan.Return); }
    else AdjustStrength();
}

void Seek(float step)
{
    if (SearchDone()) { SetPlan(Plan.Return); return; }

    // Raise whatever carries more than its share. Wheels already at their limit
    // can't help, so they don't set the share.
    if (tipping || onWheels < BELLY_WARN || Tilt() >= cfgMaxTilt) return;
    double total = 0;
    pool.Clear();
    foreach (var w in wheels)
    {
        if (!w.Loaded || w.Block.Height >= Top(w)) continue;
        total += w.Load;
        pool.Add(w);
    }
    // Plain average here: the search keeps the best position whatever it tries.
    foreach (var w in pool)
        if (w.Load >= total / pool.Count * 0.999 && Above(w, Floor())) w.Block.Height = Math.Min(Top(w), w.Block.Height + (float)(step * w.Scale));
}

void Return(float step)
{
    float change = cfgStrengthRate / 2f;
    bool moved = false;
    foreach (var w in wheels)
    {
        if (!w.Ready) continue;
        float gap = w.BestHeight - w.Block.Height, stiff = w.BestStrength - w.Block.Strength;
        if (Math.Abs(gap) > 0.0005f)
        {
            float move = (float)(step * w.Scale);
            w.Block.Height += Math.Max(-move, Math.Min(move, gap));
            moved = true;
        }
        if (Math.Abs(stiff) > 0.01f)
        {
            w.Block.Strength += Math.Max(-change, Math.Min(change, stiff));
            moved = true;
        }
    }
    if (!moved) SetPlan(stiffened || cfgStrengthRate <= 0 ? Plan.Hold : Plan.Stiffen);
}

// Evens out the load without lowering the body on purpose.
void Drive(float step)
{
    AdjustStrength();
    bool level = !tipping && onWheels > BELLY_WARN && Tilt() < cfgMaxTilt;
    float spare = float.MaxValue;
    foreach (var w in wheels)
    {
        if (!w.Loaded) continue;
        float h = w.Block.Height;
        if (w.Raised && w.Give)
        {
            if (level && CanSink(w) && h < Top(w) && Sag(w.Block) > RAISED_TOUCH * w.Scale) w.Block.Height = Math.Min(Top(w), h + (float)(RAISED_GIVE / 6 * w.Scale));
            continue;
        }
        if ((w.Load > w.Target * 1.15 || Sinking(w)) && level && CanSink(w) && h < Top(w)) h = Math.Min(Top(w), h + (float)(step * w.Scale));
        else if (h > Top(w) || (w.Load < w.Target * 0.85 && h > Rest(w) && !Sinking(w))) h = Math.Max(Rest(w), h - (float)(step * w.Scale));
        if (h != w.Block.Height) w.Block.Height = h;
        spare = Math.Min(spare, h - w.Height);
    }
    // Every loaded wheel is raised: the body is lower than it needs to be.
    if (!Tank() && spare > 0.01f && spare < float.MaxValue)
        foreach (var w in wheels)
            if (w.Loaded) w.Block.Height -= Math.Min(spare, (float)(step * w.Scale) * 0.5f);
}

// Where a wheel goes when it carries too little: its saved offset, or fully down on a raised end.
float Rest(Wheel w) { return w.Raised ? Lowest(w) : w.Height; }

bool Idle(Wheel w) { return w.Raised && !w.Loaded; }

float Lowest(Wheel w) { return Math.Min(w.Height, Math.Max(cfgLowest, w.Min)); }

double Sag(IMyMotorSuspension b) { return HangOf(b) - b.Height - Drop(b); }

// Nose up is positive, degrees.
double Pitch()
{
    Vector3D g = controller.GetNaturalGravity();
    double len = g.Length();
    return len < 0.01 ? 0 : -Math.Asin(Clamp(Vector3D.Dot(g, controller.WorldMatrix.Forward) / len)) * 180 / Math.PI;
}

double Tilt()
{
    Vector3D g = controller.GetNaturalGravity();
    double len = g.Length();
    if (len < 0.01) return 0;
    double c = Vector3D.Dot(g, controller.WorldMatrix.Down) / len;
    return Math.Acos(Math.Max(-1, Math.Min(1, c))) * 180 / Math.PI;
}

// ---------- restore ----------

void BeginRestore()
{
    ramp = 0f;
    if (controller == null) FindController();
    note = "Returning wheels to normal, keep it slow...";
    foreach (var w in wheels)
    {
        if (!Usable(w)) continue;
        w.FromHeight = w.Block.Height;
        w.FromStrength = w.Block.Strength;
    }
}

void StepRestore()
{
    // Update10 = 6 runs per second
    ramp = Math.Min(1f, ramp + 1f / (6f * Math.Max(0.2f, cfgReturn)));
    float ease = ramp * ramp * (3f - 2f * ramp);    // gentle start and finish

    foreach (var w in wheels)
    {
        if (!Usable(w)) continue;
        w.Block.Height = w.FromHeight + (w.Height - w.FromHeight) * ease;
        w.Block.Strength = w.FromStrength + (w.Strength - w.FromStrength) * ease;
    }
    if (ramp < 1f) return;

    int done = 0, wrong = 0;
    foreach (var w in wheels)
    {
        if (!Usable(w)) continue;
        w.Block.Height = w.Height;
        w.Block.Strength = w.Strength;
        done++;
        if (Math.Abs(w.Block.Height - w.Height) > 0.001f || Math.Abs(w.Block.Strength - w.Strength) > 0.01f) wrong++;
    }
    note = "Restored " + done + " of " + wheels.Count + " wheels.";
    if (wrong > 0) note += " " + wrong + " DON'T MATCH the saved settings.";
    if (logging) AddLog(note);
    mode = Mode.Idle;
    wheels.Clear();
    SaveState();
    SetUpdateRate();
}

// ---------- wheel types ----------

string TypeKey(IMyMotorSuspension b)
{
    return (b.BlockDefinition.SubtypeId + "+" + (b.Top == null ? "" : b.Top.BlockDefinition.SubtypeId)).Replace("Mirrored", "");
}

// Large 3x3 is what the settings were written for, so it needs no measuring.
bool Standard(IMyMotorSuspension b) { return b.CubeGrid.GridSize > 1 && b.BlockDefinition.SubtypeId.Contains("3x3"); }

// "hang load" for a measured type; load is 0 while unknown.
bool TypeData(IMyMotorSuspension b, out double hang, out double k)
{
    hang = cfgHang;
    k = 0;
    string text;
    if (!types.TryGetValue(TypeKey(b), out text)) return false;
    var parts = text.Split(' ');
    return parts.Length == 2 && double.TryParse(parts[0], out hang) && double.TryParse(parts[1], out k);
}

bool Drives(IMyMotorSuspension b) { return b.Propulsion && b.Power > 0; }

// "3x3" out of a suspension's subtype name.
string SizeOf(IMyMotorSuspension b)
{
    string s = b.BlockDefinition.SubtypeId;
    int i = s.LastIndexOf('x');
    return i > 0 && i < s.Length - 1 && char.IsDigit(s[i - 1]) && char.IsDigit(s[i + 1]) ? s.Substring(i - 1, 3) : s;
}

// Compares the wheels fitted now with the last look, then remembers them.
string WheelChange()
{
    var now = new HashSet<long>(rows.Where(b => GridTerminalSystem.CanAccess(b) && b.Top != null).Select(b => b.EntityId));
    int had = known.Count, added = now.Count(id => !known.Contains(id)), gone = known.Count(id => !now.Contains(id));
    known = now;
    if (added + gone == 0) return "Wheels: " + now.Count + ", no change";
    return "Wheels: had " + had + ", now " + now.Count + " (" + (added > 0 ? added + " new" : "") + (added > 0 && gone > 0 ? ", " : "") + (gone > 0 ? gone + " gone" : "") + ")";
}

// What is fitted right now. Reads only, changes nothing.
string Inventory()
{
    if (rows.Count == 0) return "";
    int driving = rows.Count(b => Drives(b));
    string text = string.Join(", ", rows.GroupBy(b => SizeOf(b)).OrderBy(g => g.Key).Select(g => g.Key + ": " + g.Count()))
        + "; " + driving + " drive, " + (rows.Count - driving) + " bumpers" + RaisedNote();
    var need = rows.Where(b => b.Top != null && !Measured(b)).Select(b => SizeOf(b)).Distinct().ToList();
    return need.Count == 0 ? text : text + "\nPark and run calibrate for: " + string.Join(", ", need);
}

bool Measured(IMyMotorSuspension b) { double h, k; return Standard(b) || TypeData(b, out h, out k); }

double HangOf(IMyMotorSuspension b) { double h, k; return b.Top != null && TypeData(b, out h, out k) ? h : cfgHang; }

double LoadFactor(IMyMotorSuspension b) { double h, k; return TypeData(b, out h, out k) && k > 0 ? k : 1; }

float MinHeight(IMyMotorSuspension b) { return b.GetProperty("Height").AsFloat().GetMinimum(b); }

float MaxHeight(IMyMotorSuspension b) { return b.GetProperty("Height").AsFloat().GetMaximum(b); }

void SaveType(string key, double hang, double k)
{
    types[key] = hang.ToString("0.0000") + " " + k.ToString("0.0000");
    if (!ini.TryParse(Me.CustomData)) return;
    ini.Set("wheeltypes", key, types[key]);
    WriteSettings();
}

// ---------- calibrate ----------

const int CAL_WAIT = 18;    // runs to let a wheel settle (3 seconds)

void Calibrate()
{
    if (mode != Mode.Idle) { note = "Turn crawl off first."; return; }
    BuildRows();
    if (controller == null || rows.Count == 0) return;
    if (controller.GetShipSpeed() > MOVING) { note = "Park first."; return; }
    var seen = new HashSet<string>();
    foreach (var b in rows)
        if (b.IsFunctional && b.Top != null && seen.Add(TypeKey(b))) probes.Add(b);
    calTick = 0;
    calResult = "";
}

void StopCalibrate()
{
    if (probes.Count > 0 && calTick > 0) probes[0].Height = calSaved;
    probes.Clear();
    calTick = 0;
}

// Lifts one wheel of the type and reads it at two offsets. Hanging free, offset + drop
// is the same at both; on the ground it isn't.
void StepCalibrate()
{
    if (controller.GetShipSpeed() > MOVING) { StopCalibrate(); note = "Calibrate stopped: moving."; SetUpdateRate(); return; }
    if (probes.Count == 0) return;
    var b = probes[0];
    float max = MaxHeight(b), range = max - MinHeight(b);
    if (calTick == 0) { calSaved = b.Height; b.Height = max; }
    else if (calTick == CAL_WAIT) { calFirst = b.Height + Drop(b); b.Height = max - range * 0.2f; }
    else if (calTick == CAL_WAIT * 2)
    {
        double second = b.Height + Drop(b);
        b.Height = calSaved;
        string key = TypeKey(b);
        if (Math.Abs(second - calFirst) < range * 0.01)
        {
            SaveType(key, (calFirst + second) / 2, 0);
            calResult += key + " ok; ";
        }
        else calResult += key + " NOT hanging, not saved; ";
    }
    calTick++;
    if (calTick <= CAL_WAIT * 3) return;    // last third: settle back

    probes.RemoveAt(0);
    calTick = 0;
    if (probes.Count > 0) return;
    note = "Calibrate: " + calResult + LoadCalibrate();
    SetUpdateRate();
}

// Parked on the flat the wheels carry the whole weight, which gives the load factor of
// one unknown type. With two or more unknown types it can't be separated.
string LoadCalibrate()
{
    double weight = controller.CalculateShipMass().PhysicalMass * controller.GetNaturalGravity().Length() / 1e6 * cfgLoadPerMN;
    double known = 0, unknown = 0;
    string type = null;
    double hang = 0;
    bool air = false;
    foreach (var b in rows)
    {
        if (b.Top == null || !Measured(b)) return "load not set (unmeasured wheels)";
        double h, k;
        bool has = TypeData(b, out h, out k);
        double raw = Math.Max(0, Sag(b)) * b.Strength * b.Strength;
        if (!Standard(b) && k <= 0 && Sag(b) < LOADED) { air = true; continue; }    // hanging: carries nothing
        if (Standard(b) || k > 0) known += raw * (has && k > 0 ? k : 1);
        else if (type == null || type == TypeKey(b)) { type = TypeKey(b); hang = h; unknown += raw; }
        else return "load not set (two new types; measure one on its own rover)";
    }
    if (type == null) return air ? "load not set for hanging wheels (fine: belly detection pauses only while they touch)" : "";
    double factor = unknown > 0 ? (weight - known) / unknown : 0;
    if (Tilt() > 5 || factor <= 0) return "load not set (needs flat ground, belly clear)";
    SaveType(type, hang, factor);
    return "load " + factor.ToString("0.00");
}

// ---------- block lookup ----------

bool FindWheels()
{
    found.Clear();
    if (cfgGroup.Length > 0)
    {
        var group = GridTerminalSystem.GetBlockGroupWithName(cfgGroup);
        if (group == null) { note = "Group not found: " + cfgGroup; return false; }
        group.GetBlocksOfType(found, b => b.IsSameConstructAs(Me));
    }
    else
    {
        GridTerminalSystem.GetBlocksOfType(found, b => b.IsSameConstructAs(Me));
    }
    if (found.Count == 0) { note = "No wheel suspensions found."; return false; }
    found.Sort((a, b) => string.Compare(a.CustomName, b.CustomName));
    return true;
}

void FindController()
{
    controller = null;
    GridTerminalSystem.GetBlocksOfType(controllers, b => b.IsSameConstructAs(Me));
    foreach (var c in controllers)
    {
        if (cfgController.Length > 0)
        {
            if (c.CustomName == cfgController) { controller = c; return; }
        }
        else if (controller == null || c.IsMainCockpit) controller = c;
    }
}

// The seat being driven, or the main cockpit when nobody is driving.
IMyShipController Seat()
{
    foreach (var c in controllers)
        if (GridTerminalSystem.CanAccess(c) && c.IsUnderControl) return c;
    return controller;
}

bool Usable(Wheel w)
{
    return w.Block != null && GridTerminalSystem.CanAccess(w.Block);
}

float GetSpeed(IMyMotorSuspension b)
{
    return b.GetProperty(SPEED_PROP) == null ? 0f : b.GetValueFloat(SPEED_PROP);
}

void SetUpdateRate()
{
    Runtime.UpdateFrequency = mode == Mode.Idle && !diag && !logging && go == Go.None && probes.Count == 0 ? UpdateFrequency.None : UpdateFrequency.Update10;
}

// ---------- display ----------

// Fixes which wheels are listed and in what order: front to back, left to right.
void BuildRows()
{
    FindController();
    rows.Clear();
    if (mode == Mode.Idle)
    {
        LoadConfig();
        if (FindWheels()) rows.AddRange(found);
    }
    else
    {
        foreach (var w in wheels) if (w.Block != null) rows.Add(w.Block);
    }
    LabelRows();
}

void LabelRows()
{
    labels.Clear();
    axleOf.Clear();
    gapAxle = 0;
    double longest = 0;
    axles = 0;
    if (controller == null || rows.Count == 0) return;
    Vector3D fwd = controller.WorldMatrix.Forward, right = controller.WorldMatrix.Right;

    // Centre line comes from the wheels, so an off-centre cockpit is fine.
    double lo = double.MaxValue, hi = double.MinValue;
    foreach (var b in rows)
    {
        double x = Along(b, right);
        lo = Math.Min(lo, x);
        hi = Math.Max(hi, x);
    }
    double centre = (lo + hi) / 2;

    rows.Sort((a, b) => Along(b, fwd).CompareTo(Along(a, fwd)));
    var sorted = new List<IMyMotorSuspension>();
    var axle = new List<IMyMotorSuspension>();
    for (int i = 0; i < rows.Count; i++)
    {
        axle.Add(rows[i]);
        bool last = i == rows.Count - 1 || Along(rows[i], fwd) - Along(rows[i + 1], fwd) > (Me.CubeGrid.GridSize < 1 ? AXLE_GAP * 0.2 : AXLE_GAP);
        if (!last) continue;

        axles++;
        axle.Sort((a, b) => Along(a, right).CompareTo(Along(b, right)));
        int left = 0, rightCount = 0;
        foreach (var b in axle)
        {
            double x = Along(b, right) - centre;
            if (x < -0.5) left++; else if (x > 0.5) rightCount++;
        }
        for (int k = 0; k < axle.Count; k++)
        {
            double x = Along(axle[k], right) - centre;
            string side = "M";
            if (x < -0.5) side = "L" + RowName(k + 1, left);
            else if (x > 0.5) side = "R" + RowName(axle.Count - k, rightCount);
            labels[axle[k].EntityId] = axles + side;
            axleOf[axle[k].EntityId] = axles;
        }
        double space = i < rows.Count - 1 ? Along(rows[i], fwd) - Along(rows[i + 1], fwd) : 0;
        if (space > longest) { longest = space; gapAxle = axles; }
        sorted.AddRange(axle);
        axle.Clear();
    }
    rows.Clear();
    rows.AddRange(sorted);
    middleX = centre;
    FindOutriggers(fwd, right);
    FindRaised();
}

// Sets at either end that can't reach as low as the level wheels (the middle value).
void FindRaised()
{
    raised.Clear();
    levelAxles.Clear();
    levelAxles.AddRange(mainAxles);
    if (cfgRaised <= 0 || mainAxles.Count < 3) return;
    var low = new Dictionary<int, double>();
    foreach (int a in mainAxles)
    {
        double most = double.MinValue;
        foreach (var b in rows)
            if (axleOf[b.EntityId] == a && !outer.Contains(b.EntityId) && GridTerminalSystem.CanAccess(b) && b.Top != null) most = Math.Max(most, Reach(b));
        low[a] = most > double.MinValue ? most : double.MaxValue;    // no wheels fitted: not a raised end
    }
    double level = low.Values.OrderBy(v => v).ElementAt(low.Count / 2) - cfgRaised;
    while (levelAxles.Count > 2 && low[levelAxles[0]] < level) { raised.Add(levelAxles[0]); levelAxles.RemoveAt(0); }
    while (levelAxles.Count > 2 && low[levelAxles[levelAxles.Count - 1]] < level) { raised.Add(levelAxles[levelAxles.Count - 1]); levelAxles.RemoveAt(levelAxles.Count - 1); }
    if (raised.Count == 0) return;

    // The middle is the longest gap between level sets.
    double longest = 0, back = 0;
    foreach (var b in rows)
    {
        int a = axleOf[b.EntityId];
        double z = -Along(b, controller.WorldMatrix.Forward);
        if (a > levelAxles[0] && a <= levelAxles[levelAxles.Count - 1] && z - back > longest) { longest = z - back; gapAxle = a - 1; }
        back = z;
    }
}

string RaisedNote()
{
    if (raised.Count == 0) return "";
    int front = raised.Count(a => a < levelAxles[0]);
    return ". Raised sets: " + front + " front, " + (raised.Count - front) + " back";
}

// An outrigger sits well outside the usual row width and has a wheel inside it.
void FindOutriggers(Vector3D fwd, Vector3D right)
{
    outer.Clear();
    mainAxles.Clear();
    var widths = new List<double>();
    double length = Along(rows[0], fwd) - Along(rows[rows.Count - 1], fwd);
    reachBack = axles > 1 ? Math.Max(1, length / (axles - 1) * 1.2) : 1;
    for (int a = 1; a <= axles; a++)
    {
        double widest = 0;
        foreach (var b in rows)
            if (axleOf[b.EntityId] == a) widest = Math.Max(widest, Math.Abs(Along(b, right) - middleX));
        widths.Add(widest);
    }
    widths.Sort();
    double usual = widths[(widths.Count - 1) / 2];
    foreach (var b in rows)
    {
        double x = Along(b, right) - middleX;
        if (Math.Abs(x) <= usual * WIDE) continue;
        foreach (var c in rows)
        {
            double inside = Along(c, right) - middleX;
            if (inside * x > 0 && Math.Abs(inside) <= usual * WIDE && Math.Abs(Along(b, fwd) - Along(c, fwd)) <= reachBack)
            {
                outer.Add(b.EntityId);
                break;
            }
        }
    }
    for (int a = 1; a <= axles; a++)
        foreach (var b in rows)
            if (axleOf[b.EntityId] == a && !outer.Contains(b.EntityId)) { mainAxles.Add(a); break; }
}

// Outriggers give way while the wheels inside them hang.
void ReadOutriggers()
{
    if (outer.Count == 0) return;
    double roll = Roll();
    foreach (var w in wheels)
    {
        w.Outer = outer.Contains(w.Id);
        if (!w.Outer && w.Raised) continue;    // see ReadRaised
        if (!w.Outer || !w.Ready) { w.Give = false; continue; }
        int inside = 0, down = 0;
        foreach (var o in wheels)
        {
            if (!o.Ready || Idle(o) || outer.Contains(o.Id) || (o.X - middleX) * (w.X - middleX) <= 0 || Math.Abs(o.Z - w.Z) > reachBack) continue;
            inside++;
            if (o.Loaded) down++;
        }
        bool downhill = Math.Abs(roll) > SIDE_SLOPE && roll * (w.X - middleX) > 0;
        if (inside == 0 || downhill || tipping || margin < TipLimit() * 2) w.Give = false;
        else if (down < inside * GIVE_ON) w.Give = true;
        else if (down >= inside * GIVE_OFF) w.Give = false;
    }
}

// A raised end that touches gives way until the next set in is down on its side.
void ReadRaised()
{
    if (raised.Count == 0) return;
    foreach (var w in wheels)
    {
        int axle, other;
        if (!w.Raised) continue;
        if (!w.Ready || !w.Loaded || tipping || margin < TipLimit() * 2 || !axleOf.TryGetValue(w.Id, out axle)) { w.Give = false; continue; }
        int next = mainAxles[mainAxles.IndexOf(axle) + (axle < levelAxles[0] ? 1 : -1)], count = 0, down = 0;
        foreach (var o in wheels)
        {
            if (!o.Ready || outer.Contains(o.Id) || (o.X - middleX) * (w.X - middleX) < 0 || !axleOf.TryGetValue(o.Id, out other) || other != next) continue;
            count++;
            if (o.Loaded) down++;
        }
        if (count == 0 || down >= count * GIVE_OFF) w.Give = false;
        else if (down < count * GIVE_ON) w.Give = true;
    }
}

// Right side low is positive, degrees.
double Roll()
{
    Vector3D g = controller.GetNaturalGravity();
    double len = g.Length();
    return len < 0.01 ? 0 : Math.Asin(Clamp(Vector3D.Dot(g, controller.WorldMatrix.Right) / len)) * 180 / Math.PI;
}

// number: 1 = outermost
string RowName(int number, int count)
{
    if (count == 1) return "";
    if (count == 2) return number == 1 ? "O" : "I";
    return number.ToString();
}

double Along(IMyTerminalBlock b, Vector3D axis)
{
    return Vector3D.Dot(b.GetPosition() - controller.GetPosition(), axis);
}

double Drop(IMyMotorSuspension b)
{
    return Vector3D.Dot(b.Top.GetPosition() - b.GetPosition(), controller.WorldMatrix.Down);
}

void Show()
{
    BuildText();
    Echo(sb.ToString());
    screen.WriteText(sb.ToString());

    // Fit the text to whatever screen size this PB has.
    Vector2 size = screen.MeasureStringInPixels(sb, "Monospace", 1f);
    if (size.X > 0 && size.Y > 0)
    {
        float fit = 0.95f * Math.Min(screen.SurfaceSize.X / size.X, screen.SurfaceSize.Y / size.Y);
        screen.FontSize = Math.Max(0.2f, Math.Min(1f, fit));
    }
}

void BuildText()
{
    sb.Clear();
    sb.Append("CRAWL v").Append(VERSION).Append(": ").Append(mode == Mode.Idle ? "OFF" : mode == Mode.Crawl ? "ON" : "RESTORING");
    sb.Append(mode == Mode.Idle && !diag && !logging ? "  (idle)" : "  (live)").Append('\n');
    if (go == Go.Before) sb.Append("TEST starting\n");
    else if (go == Go.Running) sb.Append("TEST running, ").Append(Math.Max(0f, goLength - goTicks / 6f).ToString("0")).Append(" s left\n");
    else if (go == Go.After) sb.Append("TEST restoring wheels\n");
    if (rollGyro != null) sb.Append("ROLL ASSIST ACTIVE\n");
    if (logging) sb.Append("LOGGING ").Append((logTicks / 6f).ToString("0")).Append(" s, ").Append(logCount).Append(" lines").Append(logBlocks.Count > 0 ? ", part " + (logPart + 1) + " of " + (LogParts() + 1) : "").Append(logDropped > 0 ? ", FULL" : "").Append('\n');
    if (note.Length > 0) sb.Append(note).Append('\n');

    if (controller != null && !GridTerminalSystem.CanAccess(controller)) controller = null;
    if (controller == null) sb.Append("No cockpit/remote found: pos, drop and sag unavailable\n");

    double most = 0;
    int missing = 0, carrying = 0;
    foreach (var b in rows)
    {
        if (!GridTerminalSystem.CanAccess(b) || b.Top == null) { missing++; continue; }
        if (controller == null) continue;
        double sag = Sag(b);
        most = Math.Max(most, sag);
        if (sag > LOADED) carrying++;
    }

    if (mode == Mode.Crawl)
        sb.Append(steps.Count > 0 ? "Scripted steps" : cfgBalance ? "Plan " + plan.ToString().ToUpper() + "  spread " + spread.ToString("0.0") + " of " + possible.ToString("0") + "  on wheels " + (onWheels * 100).ToString("0") + "%" + "  tip margin " + margin.ToString("0.0") + " m" + (plan == Plan.Lift ? "  HIGH CENTRED: BACK OUT" : "") + (tipping ? "  TIPPING" : "") + (Tank() && plan == Plan.Drive ? "  TANK" : "") + (few ? "  FEW WHEELS" + (heading > 0 ? " (fwd)" : heading < 0 ? " (rev)" : "") : "") + (crest ? "  CREST" : "") + Giving() : "Balancing off in Custom Data").Append('\n');
    if (mode == Mode.Crawl) carrying = loadedCount;    // show the count the balancing uses
    sb.Append("Loaded ").Append(carrying).Append('/').Append(rows.Count - missing);
    if (missing > 0) sb.Append("  MISSING ").Append(missing);
    sb.Append("  axles ").Append(axles).Append("  max sag ").Append(most.ToString("0.000"));
    if (controller != null)
        sb.Append("  tilt ").Append(Tilt().ToString("0.0")).Append("  speed ").Append(controller.GetShipSpeed().ToString("0.0")).Append(" m/s");
    sb.Append('\n');
    if (controller != null)
        sb.Append("Front = ").Append(controller.CustomName).Append(controller.IsMainCockpit ? " (main)" : " (NOT set as main cockpit)").Append('\n');
    if (rows.Count > 0 && GridTerminalSystem.CanAccess(rows[0]))
    {
        float powerLow = 999, powerHigh = 0, gripLow = 999, gripHigh = 0;
        int driven = 0, count = 0;
        foreach (var b in rows)
        {
            if (!GridTerminalSystem.CanAccess(b)) continue;
            count++;
            powerLow = Math.Min(powerLow, b.Power); powerHigh = Math.Max(powerHigh, b.Power);
            gripLow = Math.Min(gripLow, b.Friction); gripHigh = Math.Max(gripHigh, b.Friction);
            if (Drives(b)) driven++;
        }
        sb.Append("power ").Append(powerLow.ToString("0")).Append('-').Append(powerHigh.ToString("0"))
          .Append("  friction ").Append(gripLow.ToString("0")).Append('-').Append(gripHigh.ToString("0"))
          .Append("  driven ").Append(driven).Append('/').Append(count).Append('\n');
    }
    sb.Append("wheel pos          offset   drop    sag   str km/h reach name\n");
    reachLow = 1e9;
    if (controller != null)
        foreach (var b in rows)
            if (GridTerminalSystem.CanAccess(b) && b.Top != null) reachLow = Math.Min(reachLow, Reach(b));
    foreach (var b in rows)
    {
        if (!GridTerminalSystem.CanAccess(b)) { sb.Append("(missing block)\n"); continue; }
        Row(b);
    }
}

// How low the bottom of the tyre is with the wheel hanging at its lowest offset.
double Reach(IMyMotorSuspension b)
{
    var size = b.Top.Max - b.Top.Min;
    double radius = (Math.Max(size.X, Math.Max(size.Y, size.Z)) + 1) * b.Top.CubeGrid.GridSize / 2;
    return Along(b, controller.WorldMatrix.Down) - Math.Max(cfgLowest, MinHeight(b)) + HangOf(b) + radius;
}

string Giving()
{
    int n = 0;
    foreach (var w in wheels) if (w.Give && w.Ready) n++;
    return n > 0 && plan == Plan.Drive ? " out" + n : "";
}

string Label(IMyMotorSuspension b)
{
    string label;
    return labels.TryGetValue(b.EntityId, out label) ? label : "?";
}

void Row(IMyMotorSuspension b)
{
    string pos = "-", drop = "-", sag = "-", reach = "-";
    if (controller != null)
    {
        double f = Along(b, controller.WorldMatrix.Forward), r = Along(b, controller.WorldMatrix.Right);
        pos = (f < 0 ? "B" : "F") + Math.Abs(f).ToString("0.0") + (r < 0 ? " L" : " R") + Math.Abs(r).ToString("0.0");
        if (b.Top != null)
        {
            drop = Drop(b).ToString("0.000");
            sag = Sag(b).ToString("0.000");
            reach = (Reach(b) - reachLow).ToString("0.00");
        }
    }
    if (b.Top == null) drop = "NOWHL";
    string name = b.CustomName.Length > 16 ? b.CustomName.Substring(b.CustomName.Length - 16) : b.CustomName;

    string label = Label(b);
    if (!b.IsFunctional) label += "!";

    sb.Append(label.PadRight(5)).Append(' ')
      .Append(pos.PadRight(12)).Append(' ')
      .Append(b.Height.ToString("0.00").PadLeft(6)).Append(' ')
      .Append(drop.PadLeft(6)).Append(' ')
      .Append(sag.PadLeft(6)).Append(' ')
      .Append(b.Strength.ToString("0.0").PadLeft(5)).Append(' ')
      .Append(GetSpeed(b).ToString("0").PadLeft(4)).Append(' ')
      .Append(reach.PadLeft(5)).Append(' ')
      .Append(name).Append('\n');
}

// Settings stay above the --- line; the snapshot replaces whatever is below it.
void Snap()
{
    note = "";
    BuildText();
    if (controller != null)
        sb.Append("mass ").Append(controller.CalculateShipMass().PhysicalMass.ToString("0")).Append(" kg  gravity ")
          .Append(controller.GetNaturalGravity().Length().ToString("0.00")).Append(" m/s2\n");

    WriteBelow(sb.ToString());
    note = "Snapshot written to Custom Data.";
}

void WriteBelow(string text)
{
    string data = Me.CustomData;
    int cut = data.IndexOf("\n---");
    if (cut >= 0) data = data.Substring(0, cut);
    Me.CustomData = data.TrimEnd() + "\n---\n" + text;
}

// ---------- logging ----------

void LogOn()
{
    if (logging) { note = "Already logging."; return; }
    note = "";
    BuildRows();
    if (controller == null) { note = "Can't log without a cockpit or remote."; return; }

    logLines.Clear();
    tracks.Clear();
    logTicks = logSize = logDropped = logPart = logCount = 0;
    runGyro = runOverride = runLeft = runRight = rollCount = 0;
    inNose = inYaw = inRoll = inSteer = rateNose = rateYaw = rateRoll = 0;
    logFirst = logUsed = logGyro = logSteer = "";
    logFrom = 0;
    logText.Clear();
    logPlace = controller.GetPosition();
    runTilt = runPitch = runRoll = runBounce = runSpeed = runSpread = runPath = 0;
    runLowSpread = runMargin = 999;
    runTicks = runTipping = 0;
    runLast = logPlace;
    logState = "";
    logMass = logStartMass = controller.CalculateShipMass().PhysicalMass;
    logPlan = PlanName();
    BuildText();
    logStart = sb.ToString();
    FindLogBlocks();
    FindGyros();
    foreach (var b in rows)
    {
        if (!GridTerminalSystem.CanAccess(b) || b.Top == null) continue;
        double sag = Sag(b);
        tracks[b.EntityId] = new Track { Sag = sag, Start = sag, Min = sag, Max = sag, Offset = b.Height, Strength = b.Strength };
    }
    logging = true;
}

string PlanName()
{
    return mode == Mode.Crawl ? "crawl " + (steps.Count > 0 ? "steps" : cfgBalance ? plan.ToString().ToUpper() : "(balance off)") : mode == Mode.Idle ? "crawl off" : "restoring";
}

void StepLog()
{
    logTicks++;
    if (controller == null || !GridTerminalSystem.CanAccess(controller)) return;

    string now = PlanName();
    if (now != logPlan) { logPlan = now; AddLog(now); }
    LogDriver();

    if (logTicks % 6 == 0)
    {
        float mass = controller.CalculateShipMass().PhysicalMass;
        if (Math.Abs(mass - logMass) > LOG_MASS)
        {
            AddLog("mass " + mass.ToString("0") + " (" + (mass - logMass).ToString("+0;-0") + ")");
            logMass = mass;
        }
    }

    // Pitch: nose up is positive. Roll: leaning right is positive.
    Vector3D g = controller.GetNaturalGravity();
    double glen = Math.Max(0.01, g.Length()), speed = controller.GetShipSpeed();
    double pitch = -Math.Asin(Clamp(Vector3D.Dot(g, controller.WorldMatrix.Forward) / glen)) * 180 / Math.PI;
    double roll = Math.Asin(Clamp(Vector3D.Dot(g, controller.WorldMatrix.Right) / glen)) * 180 / Math.PI;
    double bounce = Math.Abs(Vector3D.Dot(controller.GetShipVelocities().LinearVelocity, controller.WorldMatrix.Down));
    Vector3D place = controller.GetPosition();
    if (speed > MOVING) runPath += (place - runLast).Length();
    runLast = place;
    if (mode == Mode.Crawl && wheels.Count > 0 && readyCount > 0)
    {
        runTicks++;
        runSpread += spread;
        runLowSpread = Math.Min(runLowSpread, spread);
        runMargin = Math.Min(runMargin, margin);
        if (tipping) runTipping++;
        runTilt = Math.Max(runTilt, Tilt());
        if (Math.Abs(pitch) > Math.Abs(runPitch)) runPitch = pitch;
        if (Math.Abs(roll) > Math.Abs(runRoll)) runRoll = roll;
        runBounce = Math.Max(runBounce, bounce);
        runSpeed = Math.Max(runSpeed, speed);
    }

    if (mode != Mode.Idle && logTicks % 6 == 0)
    {
        string state = "loaded " + loadedCount + " spread " + spread.ToString("0.0") + (tipping ? " TIPPING" : "") + (few ? " few" : "") + (Tank() && plan == Plan.Drive ? " tank" : "") + (crest ? " crest" : "") + Giving();
        if (cfgLoadPerMN > 0) state += " onwheels " + (onWheels * 100).ToString("0") + "%";
        state += " margin " + margin.ToString("0") + " pitch " + pitch.ToString("0.0") + " roll " + roll.ToString("0.0");
        if (speed > MOVING)
            state += (heading < 0 ? " REVERSE" : "") + (trying ? " throttle" : "") + " speed " + speed.ToString("0.0") + " limit " + (wheels.Count > 0 && Usable(wheels[0]) ? GetSpeed(wheels[0].Block) : 0f).ToString("0") + " at " + runPath.ToString("0") + " m bounce " + bounce.ToString("0.00");
        double along = Vector3D.Dot(controller.GetShipVelocities().LinearVelocity, controller.WorldMatrix.Forward);
        double push = (along - lastAlong + g.Length() * Math.Sin(pitch * Math.PI / 180)) * mass / 1e6;
        lastAlong = along;
        if (speed > MOVING && mass > 0) state += " thrust " + push.ToString("0.0") + " MN";
        if (state != logState) { logState = state; AddLog(state); }
    }

    foreach (var b in rows)
    {
        Track t;
        if (!GridTerminalSystem.CanAccess(b) || b.Top == null || !tracks.TryGetValue(b.EntityId, out t)) continue;
        double sag = Sag(b);
        t.Min = Math.Min(t.Min, sag);
        t.Max = Math.Max(t.Max, sag);
        // At most one line per wheel per second, or every 6 seconds while moving.
        if (logTicks - t.Tick < (controller.GetShipSpeed() > MOVING ? 36 : 6)) continue;
        bool moved = Math.Abs(b.Height - t.Offset) > 0.0005f;
        bool stiffer = Math.Abs(b.Strength - t.Strength) > 0.4f;
        if (!moved && !stiffer && Math.Abs(sag - t.Sag) < cfgLogChange) continue;

        string line = Label(b).PadRight(4) + " sag " + sag.ToString("0.000") + " (" + (sag - t.Sag).ToString("+0.000;-0.000") + ")";
        if (moved) line += " offset " + b.Height.ToString("0.00");
        if (stiffer) line += " str " + b.Strength.ToString("0.0");
        AddLog(line);
        t.Strength = b.Strength;
        t.Sag = sag;
        t.Offset = b.Height;
        t.Changes++;
        t.Tick = logTicks;
    }
}

double Clamp(double v) { return Math.Max(-1, Math.Min(1, v)); }

void AddLog(string line)
{
    line = (logTicks / 6f).ToString("0.0") + " " + line + "\n";
    logCount++;
    int room = logPart > 0 ? LOG_BLOCK : logBlocks.Count > 0 ? logRoom : logRoom / 2;
    if (logPart < LogParts() && logText.Length + line.Length > room) ClosePart();
    if (logPart < LogParts()) { logText.Append(line); return; }

    logLines.Enqueue(line);
    logSize += line.Length;
    room = logBlocks.Count > 0 ? LOG_BLOCK : logRoom / 2;
    while (logSize > room)
    {
        logSize -= logLines.Dequeue().Length;
        logDropped++;
    }
}

// Parts that are kept whole. One more after these holds the end of the log.
int LogParts() { return Math.Max(1, logBlocks.Count); }

void ClosePart()
{
    if (logPart == 0) logFirst = logText.ToString();
    else WritePart(logBlocks[logPart - 1], logText.ToString());
    logText.Clear();
    logPart++;
    logFrom = logTicks / 6f;
}

// Written as soon as a part is full, so a crash or reload can't lose it.
void WritePart(IMyTerminalBlock b, string text)
{
    bool there = GridTerminalSystem.CanAccess(b);
    if (there)
        b.CustomData = LOG_HEAD + "v" + VERSION + " part " + (logPart + 1) + ", " + logFrom.ToString("0.0") + " to " + (logTicks / 6f).ToString("0.0") + " s\n" + text;
    logUsed += "part " + (logPart + 1) + (there ? " is in: " : " LOST, block gone: ") + b.CustomName + "\n";
}

void FindLogBlocks()
{
    logSkipped = "";
    GridTerminalSystem.GetBlocksOfType(logBlocks, b => b != Me && b.IsSameConstructAs(Me) && b.CustomName.ToLower().Contains(LOG_TAG));
    // Never overwrite Custom Data that isn't an old log.
    for (int i = logBlocks.Count - 1; i >= 0; i--)
    {
        string data = logBlocks[i].CustomData;
        if (data.Trim().Length == 0 || data.StartsWith(LOG_HEAD)) continue;
        logSkipped += "not used, has its own Custom Data: " + logBlocks[i].CustomName + "\n";
        logBlocks.RemoveAt(i);
    }
    logBlocks.Sort((a, b) => { int c = string.CompareOrdinal(a.CustomName, b.CustomName); return c != 0 ? c : a.EntityId.CompareTo(b.EntityId); });

    // What fits here next to the settings, both readouts and the summary.
    int cut = Me.CustomData.IndexOf("\n---");
    logRoom = Math.Max(8000, 61000 - (cut >= 0 ? cut : Me.CustomData.Length) - 2 * logStart.Length - 50 * rows.Count - 2000);
}

void FindGyros()
{
    GridTerminalSystem.GetBlocksOfType(gyros, b => b.IsSameConstructAs(Me));
    var kinds = new Dictionary<string, int>();
    foreach (var g in gyros)
    {
        string kind = g.BlockDefinition.SubtypeId + " at " + (g.GyroPower * 100).ToString("0") + "%" + (g.IsWorking ? "" : " OFF") + (g.GyroOverride ? " OVERRIDE" : "");
        int n;
        kinds.TryGetValue(kind, out n);
        kinds[kind] = n + 1;
    }
    logGyros = "GYROS " + gyros.Count + "\n";
    foreach (var k in kinds) logGyros += k.Value + " x " + k.Key + "\n";
}

// Gyro and steering lines, once a second and only when something changed.
void LogDriver()
{
    var m = controller.WorldMatrix;
    IMyShipController seat = Seat();

    // The game turns mouse / 20 and roll x 0.2 into the share of full gyro torque.
    double nose = -seat.RotationIndicator.X / 20.0, yaw = seat.RotationIndicator.Y / 20.0, roll = seat.RollIndicator * 0.2;
    double size = Math.Sqrt(nose * nose + yaw * yaw);
    if (size > 1) { nose /= size; yaw /= size; }
    inNose = Stronger(inNose, nose);
    inYaw = Stronger(inYaw, yaw);
    inRoll = Stronger(inRoll, Clamp(roll));
    inSteer = Stronger(inSteer, seat.MoveIndicator.X);
    if (seat.MoveIndicator.X < -0.1f) runLeft++;
    if (seat.MoveIndicator.X > 0.1f) runRight++;

    var v = controller.GetShipVelocities();
    const double DEG = 180 / Math.PI;
    rateNose = Stronger(rateNose, Vector3D.Dot(v.AngularVelocity, m.Right) * DEG);
    rateYaw = Stronger(rateYaw, -Vector3D.Dot(v.AngularVelocity, m.Up) * DEG);
    rateRoll = Stronger(rateRoll, Vector3D.Dot(v.AngularVelocity, m.Forward) * DEG);

    int on = 0, forced = 0;
    double toNose = 0, toYaw = 0, toRoll = 0;
    foreach (var g in gyros)
    {
        if (!GridTerminalSystem.CanAccess(g) || !g.IsWorking) continue;
        on++;
        if (!g.GyroOverride) continue;
        forced++;
        // The block reports each axis with its sign flipped.
        var w = g.WorldMatrix;
        Vector3D to = w.Right * -g.Pitch + w.Up * -g.Yaw + w.Forward * g.Roll;
        toNose += Vector3D.Dot(to, m.Right) * DEG;
        toYaw -= Vector3D.Dot(to, m.Up) * DEG;
        toRoll += Vector3D.Dot(to, m.Forward) * DEG;
    }
    if (on > 0 && (Math.Abs(nose) > 0.02 || Math.Abs(yaw) > 0.02 || Math.Abs(roll) > 0.02)) runGyro++;
    if (forced > 0) runOverride++;
    if (logTicks % 6 != 0) return;

    string line = "gyro " + on + " on override " + forced + Three(" input", inNose * 100, inYaw * 100, inRoll * 100, 1, "0", "%");
    if (forced > 0) line += Three(" target", toNose / forced, toYaw / forced, toRoll / forced, 0.1, "0.0", "");
    line += Three(" turning", rateNose, rateYaw, rateRoll, 0.5, "0.0", "");
    if (line != logGyro) { logGyro = line; AddLog(line); }

    line = "steer" + (inSteer < -0.1 ? " A" : inSteer > 0.1 ? " D" : " -") + Angles();
    double side = Vector3D.Dot(v.LinearVelocity, m.Right);
    if (Math.Abs(side) >= 0.2) line += " slide " + (side < 0 ? "L" : "R") + Math.Abs(side).ToString("0.0");
    if (line != logSteer) { logSteer = line; AddLog(line); }
    inNose = inYaw = inRoll = inSteer = rateNose = rateYaw = rateRoll = 0;
}

double Stronger(double a, double b) { return Math.Abs(b) > Math.Abs(a) ? b : a; }

string Three(string name, double nose, double yaw, double roll, double least, string format, string unit)
{
    format = "+" + format + ";-" + format;
    string s = (Math.Abs(nose) >= least ? " nose " + nose.ToString(format) + unit : "")
        + (Math.Abs(yaw) >= least ? " yaw " + yaw.ToString(format) + unit : "")
        + (Math.Abs(roll) >= least ? " roll " + roll.ToString(format) + unit : "");
    return s.Length > 0 ? name + s : "";
}

// Where the steering wheels really point, measured from the wheel itself.
string Angles()
{
    var m = controller.WorldMatrix;
    var sum = new double[axles * 2 + 2];
    var count = new int[axles * 2 + 2];
    foreach (var b in rows)
    {
        string label;
        if (!GridTerminalSystem.CanAccess(b) || b.Top == null || !b.Steering || !labels.TryGetValue(b.EntityId, out label)) continue;
        int n = 0, i = 0;
        while (i < label.Length && char.IsDigit(label[i])) n = n * 10 + label[i++] - '0';
        if (n > axles) continue;
        Vector3D axle = b.Top.WorldMatrix.Up;
        double right = Vector3D.Dot(axle, m.Right), ahead = Vector3D.Dot(axle, m.Forward);
        if (right < 0) { right = -right; ahead = -ahead; }
        int side = i < label.Length && label[i] == 'R' ? 1 : 0;
        sum[n * 2 + side] += Math.Atan2(-ahead, right) * 180 / Math.PI;
        count[n * 2 + side]++;
    }
    string s = "";
    for (int n = 1; n <= axles; n++)
    {
        int a = n * 2, b = a + 1;    // left, right
        double l = count[a] > 0 ? sum[a] / count[a] : 0, r = count[b] > 0 ? sum[b] / count[b] : 0;
        if (count[a] > 0 && count[b] > 0 && Math.Abs(l - r) < 2)
        {
            if (Math.Abs(l + r) >= 2) s += " " + n + ":" + ((l + r) / 2).ToString("+0;-0");
            continue;
        }
        if (Math.Abs(l) >= 1) s += " " + n + "L:" + l.ToString("+0;-0");
        if (Math.Abs(r) >= 1) s += " " + n + "R:" + r.ToString("+0;-0");
    }
    return s;
}

void LogOff()
{
    if (!logging) { note = "Not logging."; return; }
    logging = false;
    int parts = LogParts();
    if (logPart < parts) ClosePart();
    if (controller != null) logMass = controller.CalculateShipMass().PhysicalMass;
    note = "";
    BuildText();
    string end = sb.ToString();

    sb.Clear();
    sb.Append("LOG v").Append(VERSION).Append("  ").Append((logTicks / 6f).ToString("0.0")).Append(" s\n");
    if (controller != null && GridTerminalSystem.CanAccess(controller))
        sb.Append("mass ").Append(logStartMass.ToString("0")).Append(" -> ").Append(logMass.ToString("0"))
          .Append(" kg  gravity ").Append(controller.GetNaturalGravity().Length().ToString("0.00"))
          .Append("  drifted ").Append((controller.GetPosition() - logPlace).Length().ToString("0.00")).Append(" m\n");
    if (runTicks > 0)
        sb.Append("\nRUN  drove ").Append(runPath.ToString("0")).Append(" m, top speed ").Append(runSpeed.ToString("0.0")).Append(" m/s\n")
          .Append("spread average ").Append((runSpread / runTicks).ToString("0.0")).Append(", lowest ").Append(runLowSpread.ToString("0.0")).Append('\n')
          .Append("worst tilt ").Append(runTilt.ToString("0.0")).Append(", pitch ").Append(runPitch.ToString("0.0")).Append(", roll ").Append(runRoll.ToString("0.0")).Append('\n')
          .Append("lowest tip margin ").Append(runMargin.ToString("0.0")).Append(" m, tipping for ").Append((runTipping / 6f).ToString("0.0")).Append(" s\n")
          .Append("biggest bounce ").Append(runBounce.ToString("0.00")).Append(" m/s\n");
    sb.Append("\nDRIVER  gyro input ").Append((runGyro / 6f).ToString("0.0")).Append(" s, gyro override ").Append((runOverride / 6f).ToString("0.0"))
      .Append(" s, steering left ").Append((runLeft / 6f).ToString("0.0")).Append(" s, right ").Append((runRight / 6f).ToString("0.0")).Append(" s, roll assist ").Append(rollCount).Append(" times\n").Append(logGyros);
    sb.Append("\nSUMMARY\nwheel  start    min    max  range changes\n");
    foreach (var b in rows)
    {
        Track t;
        if (!tracks.TryGetValue(b.EntityId, out t)) continue;
        sb.Append(Label(b).PadRight(5)).Append(' ')
          .Append(t.Start.ToString("0.000").PadLeft(6)).Append(' ')
          .Append(t.Min.ToString("0.000").PadLeft(6)).Append(' ')
          .Append(t.Max.ToString("0.000").PadLeft(6)).Append(' ')
          .Append((t.Max - t.Min).ToString("0.000").PadLeft(6)).Append(' ')
          .Append(t.Changes.ToString().PadLeft(7)).Append('\n');
    }
    sb.Append("\nSTART\n").Append(logStart).Append("\nEND\n").Append(end).Append("\nCHANGES (seconds)\n");
    int body = sb.Length;    // the part list goes in here, once it is known
    sb.Append(logFirst);

    if (logLines.Count > 0)
    {
        logPart = parts;
        if (logDropped > 0) float.TryParse(logLines.Peek().Split(' ')[0], out logFrom);
        var last = new StringBuilder();
        if (logDropped > 0) last.Append("(").Append(logDropped).Append(" lines dropped before this)\n");
        foreach (var line in logLines) last.Append(line);
        if (logBlocks.Count > 0) WritePart(logBlocks[logBlocks.Count - 1], last.ToString());
        else sb.Append(last);
        logPart++;
    }
    // Parts left over from an older, longer log would only confuse.
    for (int i = Math.Max(0, logPart - 1); i < logBlocks.Count; i++)
        if (GridTerminalSystem.CanAccess(logBlocks[i])) logBlocks[i].CustomData = LOG_HEAD + "v" + VERSION + ": not needed for the last log\n";
    sb.Insert(body, logSkipped + logUsed);
    WriteBelow(sb.ToString());

    note = "Log: " + logCount + " lines, " + (logDropped > 0 ? logDropped + " DROPPED. Add a block named " + LOG_TAG : "complete") + ".\nIn this block's Custom Data" + (logUsed.Length > 0 ? " and:\n" + logUsed.TrimEnd() : ".");
    if (logSkipped.Length > 0) note += "\n" + logSkipped.TrimEnd();
}

// ---------- config and saved state ----------

void LoadConfig()
{
    // Custom Data values first, then any test values on top.
    foreach (var n in normal) SetSetting(n.Key, n.Value);
    ReadConfig();
    ApplyTrial();
}

void ReadConfig()
{
    if (!ini.TryParse(Me.CustomData))
    {
        note = "Custom Data has an error; using last good settings.";
        return;
    }
    bool changed = UpdateSettings();
    types.Clear();
    var keys = new List<MyIniKey>();
    ini.GetKeys("wheeltypes", keys);
    foreach (var key in keys) types[key.Name] = ini.Get(key).ToString("");
    cfgGroup = ini.Get(CFG, "group").ToString(cfgGroup).Trim();
    cfgController = ini.Get(CFG, "controller").ToString(cfgController).Trim();
    cfgSpeed = Math.Max(1f, ini.Get(CFG, "speedLimitKmh").ToSingle(cfgSpeed));
    cfgReturn = ini.Get(CFG, "returnSeconds").ToSingle(cfgReturn);
    cfgBalance = ini.Get(CFG, "balance").ToBoolean(cfgBalance);
    cfgMaxRaise = Math.Max(0f, ini.Get(CFG, "maxRaise").ToSingle(cfgMaxRaise));
    cfgCrest = Math.Max(0f, ini.Get(CFG, "crestRaise").ToSingle(cfgCrest));
    cfgMaxStrength = Math.Min(100f, ini.Get(CFG, "maxStrength").ToSingle(cfgMaxStrength));
    cfgStrengthRate = Math.Max(0f, ini.Get(CFG, "strengthRate").ToSingle(cfgStrengthRate));
    cfgLoadPerMN = ini.Get(CFG, "loadPerMN").ToSingle(cfgLoadPerMN);
    // Values saved by v0.10.0 belong to the old, wrong formula.
    if (!ini.ContainsKey(CFG, "minStrength") && cfgLoadPerMN > 1 && cfgLoadPerMN < 1.3f) { cfgLoadPerMN = 22f; cfgLiftOld = true; ini.Set(CFG, "loadPerMN", cfgLoadPerMN); }
    cfgSoft = Math.Max(1f, ini.Get(CFG, "minStrength").ToSingle(cfgSoft));
    cfgFloor = ini.Get(CFG, "lowestDrop").ToSingle(cfgFloor);
    cfgDipRaise = ini.Get(CFG, "dipRaise").ToSingle(cfgDipRaise);
    cfgDipFloor = Math.Min(cfgFloor, ini.Get(CFG, "dipDrop").ToSingle(cfgDipFloor));
    cfgLift = Math.Min(100f, ini.Get(CFG, "liftStrength").ToSingle(cfgLift));
    if (cfgLiftOld) { cfgLift = 50f; cfgLiftOld = false; ini.Set(CFG, "liftStrength", cfgLift); }
    cfgSquash = ini.Get(CFG, "squashLimit").ToSingle(cfgSquash);
    cfgTip = Math.Max(0f, ini.Get(CFG, "tipMargin").ToSingle(cfgTip));
    cfgSlowest = Math.Max(1f, ini.Get(CFG, "slowestKmh").ToSingle(cfgSlowest));
    cfgLowest = ini.Get(CFG, "lowestOffset").ToSingle(cfgLowest);
    cfgRate = Math.Max(0.01f, ini.Get(CFG, "moveRate").ToSingle(cfgRate));
    cfgRoll = ini.Get(CFG, "rollAssist").ToBoolean(cfgRoll);
    cfgRaised = Math.Max(0f, ini.Get(CFG, "raisedStep").ToSingle(cfgRaised));
    cfgMaxTilt = ini.Get(CFG, "maxTilt").ToSingle(cfgMaxTilt);
    cfgHang = ini.Get(CFG, "hangPoint").ToSingle(cfgHang);
    cfgLogChange = Math.Max(0.001f, ini.Get(CFG, "logChange").ToSingle(cfgLogChange));
    cfgGoSeconds = ini.Get(CFG, "testSeconds").ToSingle(cfgGoSeconds);
    cfgGoSpeed = Math.Max(1f, ini.Get(CFG, "testSpeedKmh").ToSingle(cfgGoSpeed));
    cfgGoSteps = ini.Get(CFG, "goSteps").ToString(cfgGoSteps).Trim();

    // Adds any setting that isn't there yet, e.g. after a script update.
    int added = 0;
    added += Fill("group", cfgGroup);
    added += Fill("controller", cfgController);
    added += Fill("speedLimitKmh", cfgSpeed);
    added += Fill("returnSeconds", cfgReturn);
    added += Fill("balance", cfgBalance);
    added += Fill("maxRaise", cfgMaxRaise);
    added += Fill("crestRaise", cfgCrest);
    added += Fill("maxStrength", cfgMaxStrength);
    added += Fill("strengthRate", cfgStrengthRate);
    added += Fill("tipMargin", cfgTip);
    added += Fill("loadPerMN", cfgLoadPerMN);
    added += Fill("liftStrength", cfgLift);
    added += Fill("minStrength", cfgSoft);
    added += Fill("lowestDrop", cfgFloor);
    added += Fill("dipRaise", cfgDipRaise);
    added += Fill("dipDrop", cfgDipFloor);
    added += Fill("squashLimit", cfgSquash);
    added += Fill("slowestKmh", cfgSlowest);
    added += Fill("lowestOffset", cfgLowest);
    added += Fill("moveRate", cfgRate);
    added += Fill("maxTilt", cfgMaxTilt);
    added += Fill("rollAssist", cfgRoll);
    added += Fill("raisedStep", cfgRaised);
    added += Fill("hangPoint", cfgHang);
    added += Fill("logChange", cfgLogChange);
    added += Fill("testSeconds", cfgGoSeconds);
    added += Fill("testSpeedKmh", cfgGoSpeed);
    added += Fill("goSteps", cfgGoSteps);
    if (added > 0) updated += (updated.Length > 0 ? ", " : "") + added + " added";
    if (changed || added > 0) WriteSettings();
}

int Fill(string key, string value)
{
    if (ini.ContainsKey(CFG, key)) return 0;
    ini.Set(CFG, key, value);
    return 1;
}
int Fill(string key, float value)
{
    if (ini.ContainsKey(CFG, key)) return 0;
    ini.Set(CFG, key, value);
    return 1;
}
int Fill(string key, bool value)
{
    if (ini.ContainsKey(CFG, key)) return 0;
    ini.Set(CFG, key, value);
    return 1;
}

// Writes the settings and keeps whatever is below the --- line.
void WriteSettings()
{
    string old = Me.CustomData, data = ini.ToString();
    int tail = old.IndexOf("\n---"), cut = data.IndexOf("\n---");
    if (cut >= 0) data = data.Substring(0, cut);
    Me.CustomData = data.TrimEnd() + (tail >= 0 ? old.Substring(tail) : "");
}

// Moves settings still at an old default to the new one, once. Anything else was
// chosen by the player and stays.
bool UpdateSettings()
{
    int have = ini.Get(CFG, "settingsVersion").ToInt32(0);
    if (have >= SETTINGS) return false;
    if (have < 1)
    {
        Renew("maxTilt", 20f, 30f);
        Renew("dipRaise", 1.5f, 2.2f);
        Renew("dipDrop", -0.8f, -1.6f);
        Renew("testSeconds", 90f, 180f);
        ini.Delete(CFG, "restoreSeconds");
        ini.Delete(CFG, "rollingRestoreSeconds");
        ini.Delete(CFG, "goSeconds");
    }
    ini.Set(CFG, "settingsVersion", SETTINGS);
    return true;
}

void Renew(string key, float old, float now)
{
    if (!ini.ContainsKey(CFG, key) || Math.Abs(ini.Get(CFG, key).ToSingle(now) - old) > 0.001f) return;
    ini.Set(CFG, key, now);
    updated += (updated.Length > 0 ? ", " : "") + key + " " + now;
}

void SaveState()
{
    ini.Clear();
    ini.Set("state", "mode", (int)mode);
    ini.Set("state", "test", go == Go.Running);
    if (rollGyro != null)
    {
        ini.Set("state", "gyro", rollGyro.EntityId);
        ini.Set("state", "gyroPitch", rollPitch);
        ini.Set("state", "gyroYaw", rollYaw);
        ini.Set("state", "gyroRoll", rollRoll);
    }
    foreach (var w in wheels)
    {
        string s = "w" + w.Id;
        ini.Set(s, "id", w.Id);
        ini.Set(s, "height", w.Height);
        ini.Set(s, "strength", w.Strength);
        ini.Set(s, "speed", w.Speed);
    }
    Storage = ini.ToString();
}

void LoadState()
{
    wheels.Clear();
    mode = Mode.Idle;
    if (string.IsNullOrEmpty(Storage) || !ini.TryParse(Storage)) return;

    // Reloaded in the middle of a roll: give the gyro back.
    var held = GridTerminalSystem.GetBlockWithId(ini.Get("state", "gyro").ToInt64(0)) as IMyGyro;
    if (held != null)
    {
        rollPitch = ini.Get("state", "gyroPitch").ToSingle(0f);
        rollYaw = ini.Get("state", "gyroYaw").ToSingle(0f);
        rollRoll = ini.Get("state", "gyroRoll").ToSingle(0f);
        GyroBack(held);
    }

    mode = (Mode)ini.Get("state", "mode").ToInt32(0);
    if (mode == Mode.Idle) return;
    // A reload during a test loses its timer, so restore instead of staying on.
    if (mode == Mode.Crawl && ini.Get("state", "test").ToBoolean(false)) mode = Mode.Restoring;

    int matched = 0;
    ini.GetSections(sections);
    foreach (var s in sections)
    {
        if (s == "state") continue;
        long id = ini.Get(s, "id").ToInt64(0);
        var w = new Wheel
        {
            Id = id,
            Block = GridTerminalSystem.GetBlockWithId(id) as IMyMotorSuspension,
            Height = ini.Get(s, "height").ToSingle(0f),
            Strength = ini.Get(s, "strength").ToSingle(0f),
            Speed = ini.Get(s, "speed").ToSingle(0f)
        };
        if (w.Block != null) matched++;
        wheels.Add(w);
    }

    if (matched == 0)
    {
        // Typical cause: rover was pasted from a blueprint, so block IDs changed.
        mode = Mode.Idle;
        wheels.Clear();
        note = "Saved wheels don't match this rover. Check wheel settings by hand.";
        return;
    }
    note = "Resumed after reload, " + matched + " of " + wheels.Count + " wheels.";
}
