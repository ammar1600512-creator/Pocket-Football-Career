using System.Collections.Generic;
using UnityEngine;

public class FootballMatch : MonoBehaviour
{
    private const float MatchLengthSeconds = 90f;
    private const float GoalLineX = 52.5f;
    private readonly List<Footballer> players = new List<Footballer>();

    public MatchBall Ball { get; private set; }
    public Footballer ControlledPlayer { get; private set; }
    public int NorthsideScore { get; private set; }
    public int RedhavenScore { get; private set; }
    public int NorthsideShots { get; private set; }
    public int RedhavenShots { get; private set; }
    public float ElapsedSeconds { get; private set; }
    public bool IsPaused { get; private set; }
    public bool IsFinished { get; private set; }
    public string MatchEvent { get; private set; } = "KICK-OFF  ·  NORTHSIDE ATTACKS RIGHT";
    public float NorthsidePossession { get; private set; } = 50f;

    private MobileMatchHUD hud;
    private FootballStadiumBuilder stadium;
    private float eventTimer = 4f;
    private float aiTackleTimer;
    private float possessionTimer;
    private float homePossessionSeconds;
    private Vector2 moveAxis;
    private Vector2 touchMoveAxis;
    private bool sprintHeld;
    private bool reachedHalftime;

    private void Awake()
    {
        Application.targetFrameRate = 60;
        Screen.orientation = ScreenOrientation.LandscapeLeft;
        stadium = new FootballStadiumBuilder();
        stadium.Build();
        CreateTeams();
        CreateBall();
        CreateCamera();
        hud = gameObject.AddComponent<MobileMatchHUD>();
    }

    private void Update()
    {
        if (IsPaused || IsFinished)
        {
            return;
        }

        var deltaTime = Time.deltaTime;
        ElapsedSeconds = Mathf.Min(MatchLengthSeconds, ElapsedSeconds + deltaTime);
        eventTimer -= deltaTime;
        aiTackleTimer -= deltaTime;
        possessionTimer += deltaTime;
        if (eventTimer <= 0f && !IsFinished)
        {
            MatchEvent = Ball.Owner == null
                ? "LOOSE BALL  ·  WIN THE SECOND BALL"
                : Ball.Owner.Team == FootballTeam.Northside
                    ? "NORTHSIDE IN POSSESSION"
                    : "REDHAVEN IN POSSESSION";
        }
        if (!reachedHalftime && ElapsedSeconds >= 45f)
        {
            reachedHalftime = true;
            SetEvent("SECOND HALF  ·  PLAY ON");
        }

        if (ControlledPlayer == null)
        {
            SwitchPlayer();
        }

        var keyboard = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        moveAxis = keyboard.sqrMagnitude > 0.04f ? keyboard.normalized : touchMoveAxis;

        sprintHeld = sprintHeld || Input.GetKey(KeyCode.Space);
        foreach (var player in players)
        {
            var controlled = player == ControlledPlayer;
            player.Tick(deltaTime, controlled, controlled ? moveAxis : Vector2.zero, sprintHeld);
        }

        ResolveFreeBall();
        ResolveCpuPressure();
        ResolveGoalkeeperSaves();
        CheckGoal();
        CheckOutOfBounds();
        UpdatePossession();

        if (Input.GetKeyDown(KeyCode.J)) Pass();
        if (Input.GetKeyDown(KeyCode.K)) ThroughBall();
        if (Input.GetKeyDown(KeyCode.L)) Shoot();
        if (Input.GetKeyDown(KeyCode.U)) Tackle();
        if (Input.GetKeyDown(KeyCode.I)) SwitchPlayer();
        if (ElapsedSeconds >= MatchLengthSeconds)
        {
            IsFinished = true;
            SetEvent("FULL TIME");
        }

        if (hud != null)
        {
            hud.Refresh();
        }
    }

    public void SetMove(Vector2 axis)
    {
        touchMoveAxis = Vector2.ClampMagnitude(axis, 1f);
        moveAxis = touchMoveAxis;
    }

    public void SetSprint(bool held)
    {
        sprintHeld = held;
    }

    public void TogglePause()
    {
        if (IsFinished) return;
        IsPaused = !IsPaused;
        SetEvent(IsPaused ? "MATCH PAUSED" : "MATCH RESUMED");
        if (hud != null) hud.Refresh();
    }

    public void RestartMatch()
    {
        NorthsideScore = 0;
        RedhavenScore = 0;
        NorthsideShots = 0;
        RedhavenShots = 0;
        ElapsedSeconds = 0f;
        IsFinished = false;
        IsPaused = false;
        reachedHalftime = false;
        NorthsidePossession = 50f;
        homePossessionSeconds = 0f;
        moveAxis = Vector2.zero;
        touchMoveAxis = Vector2.zero;
        sprintHeld = false;
        foreach (var player in players) player.ResetToFormation();
        ControlledPlayer = FindPlayer(FootballTeam.Northside, 10);
        Ball.ResetAt(new Vector3(-0.6f, 0.45f, 0f), ControlledPlayer);
        SetEvent("KICK-OFF  ·  NORTHSIDE ATTACKS RIGHT");
        if (hud != null) hud.Refresh();
    }

    public void Pass()
    {
        if (!CanControlledPlayerPlay()) return;
        var target = FindPassTarget(ControlledPlayer, false);
        if (target == null) return;
        Ball.KickTowards(target.transform.position + Vector3.up * 0.3f, 16f, 2.6f);
        SetEvent("PASS  ·  FIND SPACE");
    }

    public void ThroughBall()
    {
        if (!CanControlledPlayerPlay()) return;
        var target = FindPassTarget(ControlledPlayer, true);
        var direction = new Vector3(moveAxis.x, 0f, moveAxis.y);
        if (direction.sqrMagnitude < 0.15f)
        {
            direction = Vector3.right;
        }

        var destination = target != null
            ? target.transform.position + direction.normalized * 5f
            : ControlledPlayer.transform.position + direction.normalized * 18f;
        Ball.KickTowards(destination, 23f, 1.3f);
        SetEvent("THROUGH BALL  ·  RUN ONTO IT");
    }

    public void Shoot()
    {
        if (!CanControlledPlayerPlay()) return;
        var aim = Mathf.Clamp(moveAxis.y, -1f, 1f);
        var goalX = 55f;
        var targetZ = aim * 2.9f;
        Ball.KickTowards(new Vector3(goalX, 0f, targetZ), 29f, 2.1f);
        NorthsideShots++;
        SetEvent("SHOT  ·  HIT THE TARGET");
    }

    public void Tackle()
    {
        if (ControlledPlayer == null || Ball.Owner == null || Ball.Owner.Team == FootballTeam.Northside)
        {
            SetEvent("PRESS CLOSE TO THE BALL");
            return;
        }

        if (!ControlledPlayer.CanTackle())
        {
            SetEvent("TACKLE COOLDOWN");
            return;
        }

        var distance = Vector3.Distance(ControlledPlayer.transform.position, Ball.Owner.transform.position);
        if (distance < 2.25f)
        {
            Ball.GiveTo(ControlledPlayer);
            ControlledPlayer.StartTackleCooldown();
            SetEvent("CLEAN TACKLE  ·  POSSESSION WON");
        }
        else
        {
            SetEvent("CLOSE DOWN THE BALL");
        }
    }

    public void SwitchPlayer()
    {
        Footballer closest = null;
        var bestDistance = float.MaxValue;
        foreach (var player in players)
        {
            if (player.Team != FootballTeam.Northside || player.IsGoalkeeper) continue;
            var distance = Vector3.Distance(player.transform.position, Ball.transform.position);
            if (distance < bestDistance)
            {
                bestDistance = distance;
                closest = player;
            }
        }

        if (closest != null)
        {
            ControlledPlayer = closest;
            SetEvent("PLAYER SWITCHED");
        }
    }

    public Vector3 GetCpuTarget(Footballer player)
    {
        if (player.IsGoalkeeper)
        {
            var x = player.Team == FootballTeam.Northside ? -49f : 49f;
            return new Vector3(x, 0f, Mathf.Clamp(Ball.transform.position.z, -4.5f, 4.5f));
        }

        var owner = Ball.Owner;
        if (owner == null)
        {
            var nearest = FindNearest(player.Team, Ball.transform.position);
            return nearest == player
                ? new Vector3(Ball.transform.position.x, 0f, Ball.transform.position.z)
                : player.HomePosition;
        }

        if (owner.Team == player.Team)
        {
            var advance = player.Team == FootballTeam.Northside ? 4f : -4f;
            var supportX = player.HomePosition.x + Mathf.Clamp((owner.transform.position.x - player.HomePosition.x) * 0.25f, -6f, 8f);
            var supportZ = player.HomePosition.z + Mathf.Clamp((owner.transform.position.z - player.HomePosition.z) * 0.22f, -7f, 7f);
            return new Vector3(supportX + advance, 0f, supportZ);
        }

        var nearestDefender = FindNearestCpu(player.Team, owner.transform.position);
        if (nearestDefender == player)
        {
            return owner.transform.position;
        }

        var retreatX = player.HomePosition.x + (player.Team == FootballTeam.Northside ? 5f : -5f);
        return new Vector3(retreatX, 0f, player.HomePosition.z);
    }

    public void CpuShoot(Footballer shooter)
    {
        if (shooter == null || Ball.Owner != shooter) return;
        var targetX = shooter.Team == FootballTeam.Northside ? 55f : -55f;
        Ball.KickTowards(new Vector3(targetX, 0f, Random.Range(-2.2f, 2.2f)), 25f, 1.8f);
        if (shooter.Team == FootballTeam.Northside) NorthsideShots++;
        else RedhavenShots++;
        SetEvent(shooter.Team == FootballTeam.Northside ? "NORTHSIDE SHOOTS" : "REDHAVEN ATTACKS");
    }

    public bool IsUnderPressure(Footballer footballer, float radius)
    {
        foreach (var player in players)
        {
            if (player.Team == footballer.Team || player.IsGoalkeeper) continue;
            if (Vector3.Distance(player.transform.position, footballer.transform.position) < radius) return true;
        }

        return false;
    }

    public void CpuPass(Footballer passer)
    {
        if (passer == null || Ball.Owner != passer) return;
        var target = FindPassTarget(passer, false);
        if (target == null) return;
        Ball.KickTowards(target.transform.position + Vector3.up * 0.25f, 14f, 1.8f);
        SetEvent(passer.Team == FootballTeam.Northside ? "NORTHSIDE PLAYS OUT" : "REDHAVEN PLAYS THROUGH");
    }

    private void CreateTeams()
    {
        for (var teamIndex = 0; teamIndex < 2; teamIndex++)
        {
            var team = teamIndex == 0 ? FootballTeam.Northside : FootballTeam.Redhaven;
            var kit = teamIndex == 0 ? stadium.HomeKit : stadium.AwayKit;
            var trim = teamIndex == 0 ? stadium.HomeTrim : stadium.AwayTrim;
            for (var shirt = 1; shirt <= 11; shirt++)
            {
                var formation = FormationPosition(team, shirt);
                var playerRoot = new GameObject($"{team} No. {shirt}");
                var footballer = playerRoot.AddComponent<Footballer>();
                footballer.Initialize(this, team, shirt, shirt == 1, formation, shirt == 1 ? stadium.KeeperKit : kit, trim);
                players.Add(footballer);
            }
        }

        ControlledPlayer = FindPlayer(FootballTeam.Northside, 10);
        ControlledPlayer.transform.position = new Vector3(-0.6f, 0f, 0f);
    }

    private void CreateBall()
    {
        var ballObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        ballObject.name = "Match Ball";
        ballObject.transform.localScale = Vector3.one * 0.45f;
        ballObject.transform.position = new Vector3(0f, 0.45f, 0f);
        ballObject.GetComponent<Renderer>().sharedMaterial = stadium.BallMaterial;
        var body = ballObject.AddComponent<Rigidbody>();
        body.mass = 0.43f;
        body.drag = 0.08f;
        body.angularDrag = 0.07f;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        var ballCollider = ballObject.GetComponent<SphereCollider>();
        var lowFriction = new PhysicMaterial("Football low-friction surface")
        {
            dynamicFriction = 0.16f,
            staticFriction = 0.16f,
            bounciness = 0.22f,
            frictionCombine = PhysicMaterialCombine.Minimum,
            bounceCombine = PhysicMaterialCombine.Maximum
        };
        ballCollider.material = lowFriction;
        Ball = ballObject.AddComponent<MatchBall>();
        Ball.GiveTo(ControlledPlayer);
    }

    private void CreateCamera()
    {
        var cameraObject = new GameObject("Match Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(0f, 77f, -98f);
        cameraObject.transform.rotation = Quaternion.Euler(37f, 0f, 0f);
        var camera = cameraObject.AddComponent<Camera>();
        camera.fieldOfView = 54f;
        camera.nearClipPlane = 0.3f;
        camera.farClipPlane = 260f;
        camera.backgroundColor = new Color(0.025f, 0.065f, 0.045f);
        camera.clearFlags = CameraClearFlags.SolidColor;
        cameraObject.AddComponent<AudioListener>();

        var sunObject = new GameObject("Stadium Key Light");
        sunObject.transform.rotation = Quaternion.Euler(50f, -25f, 0f);
        var sun = sunObject.AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 1.25f;
        RenderSettings.ambientLight = new Color(0.42f, 0.49f, 0.43f);
    }

    private void ResolveFreeBall()
    {
        if (!Ball.IsFree || Ball.transform.position.y > 1.4f) return;
        Footballer closest = null;
        var bestDistance = 1.25f;
        foreach (var player in players)
        {
            if (player.IsGoalkeeper) continue;
            var distance = Vector3.Distance(player.transform.position, Ball.transform.position);
            if (distance < bestDistance)
            {
                closest = player;
                bestDistance = distance;
            }
        }

        if (closest == null) return;
        Ball.GiveTo(closest);
        if (closest.Team == FootballTeam.Northside) ControlledPlayer = closest;
    }

    private void ResolveCpuPressure()
    {
        if (aiTackleTimer > 0f || Ball.Owner == null || Ball.Owner.Team != FootballTeam.Northside) return;
        var pressure = FindNearest(FootballTeam.Redhaven, Ball.Owner.transform.position);
        if (pressure != null && Vector3.Distance(pressure.transform.position, Ball.Owner.transform.position) < 1.35f)
        {
            Ball.GiveTo(pressure);
            aiTackleTimer = 1.1f;
            SetEvent("REDHAVEN WINS THE BALL");
        }
    }

    private void ResolveGoalkeeperSaves()
    {
        if (!Ball.IsFree || Ball.transform.position.y > 3.2f) return;
        var ballPosition = Ball.transform.position;
        foreach (var keeper in players)
        {
            if (!keeper.IsGoalkeeper) continue;
            var defendingLeft = keeper.Team == FootballTeam.Northside && ballPosition.x < -47f && Ball.Body.velocity.x < 0f;
            var defendingRight = keeper.Team == FootballTeam.Redhaven && ballPosition.x > 47f && Ball.Body.velocity.x > 0f;
            if ((defendingLeft || defendingRight) && Mathf.Abs(ballPosition.z - keeper.transform.position.z) < 3.1f)
            {
                Ball.Body.velocity = new Vector3(-Ball.Body.velocity.x * 0.45f, 2.8f, Ball.Body.velocity.z + Random.Range(-2f, 2f));
                SetEvent("SAVED BY THE KEEPER");
                break;
            }
        }
    }

    private void CheckGoal()
    {
        var position = Ball.transform.position;
        if (Mathf.Abs(position.z) > 3.72f || position.y > 2.48f) return;
        if (position.x > GoalLineX)
        {
            NorthsideScore++;
            SetEvent("GOAL!  ·  NORTHSIDE");
            ResetAtKickoff(FootballTeam.Redhaven);
        }
        else if (position.x < -GoalLineX)
        {
            RedhavenScore++;
            SetEvent("GOAL  ·  REDHAVEN");
            ResetAtKickoff(FootballTeam.Northside);
        }
    }

    private void CheckOutOfBounds()
    {
        var position = Ball.transform.position;
        if (Mathf.Abs(position.z) > 36.5f || Mathf.Abs(position.x) > 58f)
        {
            var restartTeam = Ball.LastTouchTeam == FootballTeam.Northside
                ? FootballTeam.Redhaven
                : FootballTeam.Northside;
            ResetAtKickoff(restartTeam);
            SetEvent("BALL OUT  ·  RESTART");
        }
    }

    private void UpdatePossession()
    {
        if (possessionTimer < 1f) return;
        if (Ball.Owner != null && Ball.Owner.Team == FootballTeam.Northside)
        {
            homePossessionSeconds += possessionTimer;
        }

        var total = Mathf.Max(1f, ElapsedSeconds);
        NorthsidePossession = Mathf.Clamp(50f + ((homePossessionSeconds / total) - 0.5f) * 60f, 20f, 80f);
        possessionTimer = 0f;
    }

    private void ResetAtKickoff(FootballTeam kickoffTeam)
    {
        foreach (var player in players) player.ResetToFormation();
        var kickoff = FindPlayer(kickoffTeam, 10);
        kickoff.transform.position = kickoffTeam == FootballTeam.Northside
            ? new Vector3(-0.65f, 0f, 0f)
            : new Vector3(0.65f, 0f, 0f);
        if (kickoffTeam == FootballTeam.Northside) ControlledPlayer = kickoff;
        Ball.ResetAt(kickoff.transform.position + Vector3.up * 0.48f, kickoff);
    }

    private bool CanControlledPlayerPlay()
    {
        if (IsPaused || IsFinished) return false;
        if (ControlledPlayer == null || Ball.Owner != ControlledPlayer)
        {
            SetEvent("GET TO THE BALL TO PLAY");
            return false;
        }

        return true;
    }

    private Footballer FindPassTarget(Footballer passer, bool through)
    {
        Footballer best = null;
        var bestScore = float.MaxValue;
        var attack = passer.Team == FootballTeam.Northside ? 1f : -1f;
        foreach (var player in players)
        {
            if (player.Team != passer.Team || player == passer || player.IsGoalkeeper) continue;
            var delta = player.transform.position - passer.transform.position;
            var distance = delta.magnitude;
            var forward = delta.x * attack;
            if (through && forward < 1f) continue;
            var score = distance - forward * (through ? 1.3f : 0.45f);
            if (score < bestScore)
            {
                best = player;
                bestScore = score;
            }
        }

        return best;
    }

    private Footballer FindNearest(FootballTeam team, Vector3 point)
    {
        Footballer best = null;
        var bestDistance = float.MaxValue;
        foreach (var player in players)
        {
            if (player.Team != team || player.IsGoalkeeper) continue;
            var distance = Vector3.Distance(player.transform.position, point);
            if (distance < bestDistance)
            {
                best = player;
                bestDistance = distance;
            }
        }

        return best;
    }

    private Footballer FindNearestCpu(FootballTeam team, Vector3 point)
    {
        Footballer best = null;
        var bestDistance = float.MaxValue;
        foreach (var player in players)
        {
            if (player.Team != team || player.IsGoalkeeper || player == ControlledPlayer) continue;
            var distance = Vector3.Distance(player.transform.position, point);
            if (distance < bestDistance)
            {
                best = player;
                bestDistance = distance;
            }
        }

        return best;
    }

    private Footballer FindPlayer(FootballTeam team, int number)
    {
        foreach (var player in players)
        {
            if (player.Team == team && player.ShirtNumber == number) return player;
        }

        throw new System.InvalidOperationException($"Missing {team} player number {number}.");
    }

    private static Vector3 FormationPosition(FootballTeam team, int shirt)
    {
        var home = new[]
        {
            new Vector3(-49f, 0f, 0f),
            new Vector3(-34f, 0f, -24f),
            new Vector3(-37f, 0f, -8f),
            new Vector3(-37f, 0f, 8f),
            new Vector3(-34f, 0f, 24f),
            new Vector3(-17f, 0f, -17f),
            new Vector3(-20f, 0f, 0f),
            new Vector3(-17f, 0f, 17f),
            new Vector3(5f, 0f, -22f),
            new Vector3(1f, 0f, 0f),
            new Vector3(5f, 0f, 22f)
        };
        var position = home[Mathf.Clamp(shirt - 1, 0, 10)];
        if (team == FootballTeam.Redhaven) position.x *= -1f;
        return position;
    }

    private void SetEvent(string value)
    {
        MatchEvent = value;
        eventTimer = 2.4f;
    }
}
