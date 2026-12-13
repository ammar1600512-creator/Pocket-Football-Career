using UnityEngine;

public enum FootballTeam
{
    Northside,
    Redhaven
}

public class Footballer : MonoBehaviour
{
    public FootballTeam Team { get; private set; }
    public int ShirtNumber { get; private set; }
    public bool IsGoalkeeper { get; private set; }
    public Vector3 HomePosition { get; private set; }
    public float Stamina { get; private set; } = 100f;

    private FootballMatch match;
    private float tackleCooldown;
    private float aiDecisionCooldown;

    public void Initialize(
        FootballMatch owner,
        FootballTeam team,
        int shirtNumber,
        bool goalkeeper,
        Vector3 homePosition,
        Material kit,
        Material trim)
    {
        match = owner;
        Team = team;
        ShirtNumber = shirtNumber;
        IsGoalkeeper = goalkeeper;
        HomePosition = homePosition;

        CreatePiece(PrimitiveType.Capsule, "Shirt", transform, new Vector3(0f, 0.94f, 0f), new Vector3(0.62f, 0.77f, 0.38f), kit);
        CreatePiece(PrimitiveType.Sphere, "Head", transform, new Vector3(0f, 1.93f, 0f), new Vector3(0.37f, 0.39f, 0.37f), trim);
        CreatePiece(PrimitiveType.Capsule, "Left arm", transform, new Vector3(-0.27f, 1.0f, -0.37f), new Vector3(0.16f, 0.42f, 0.16f), kit);
        CreatePiece(PrimitiveType.Capsule, "Right arm", transform, new Vector3(-0.27f, 1.0f, 0.37f), new Vector3(0.16f, 0.42f, 0.16f), kit);
        CreatePiece(PrimitiveType.Capsule, "Left leg", transform, new Vector3(-0.24f, 0.36f, -0.14f), new Vector3(0.19f, 0.49f, 0.19f), trim);
        CreatePiece(PrimitiveType.Capsule, "Right leg", transform, new Vector3(-0.24f, 0.36f, 0.14f), new Vector3(0.19f, 0.49f, 0.19f), trim);
        transform.position = homePosition;
    }

    public void Tick(float deltaTime, bool controlled, Vector2 moveAxis, bool sprinting)
    {
        tackleCooldown = Mathf.Max(0f, tackleCooldown - deltaTime);
        aiDecisionCooldown = Mathf.Max(0f, aiDecisionCooldown - deltaTime);

        if (controlled)
        {
            var speedBoost = sprinting && Stamina > 1f ? 1.55f : 1f;
            Move(moveAxis, deltaTime, speedBoost);
            Stamina = Mathf.Clamp(Stamina + (sprinting && moveAxis.sqrMagnitude > 0.05f ? -deltaTime * 5.8f : deltaTime * 0.8f), 0f, 100f);
            return;
        }

        TickCpu(deltaTime);
    }

    public void ResetToFormation()
    {
        transform.position = HomePosition;
        Stamina = Mathf.Clamp(Stamina + 15f, 0f, 100f);
    }

    public bool CanTackle()
    {
        return tackleCooldown <= 0f;
    }

    public void StartTackleCooldown()
    {
        tackleCooldown = 1.1f;
    }

    private void TickCpu(float deltaTime)
    {
        if (match == null)
        {
            return;
        }

        var target = match.GetCpuTarget(this);
        var owner = match.Ball.Owner;
        var speed = IsGoalkeeper ? 4.0f : 5.3f;
        if (owner == this)
        {
            speed = 4.2f;
            var goalX = Team == FootballTeam.Northside ? 52f : -52f;
            target = new Vector3(goalX, 0f, Mathf.MoveTowards(transform.position.z, 0f, 2.6f * deltaTime));

            if (aiDecisionCooldown <= 0f)
            {
                var distanceToGoal = Mathf.Abs(goalX - transform.position.x);
                if (distanceToGoal < 27f)
                {
                    match.CpuShoot(this);
                    aiDecisionCooldown = 1.7f;
                    return;
                }

                if (match.IsUnderPressure(this, 3.1f))
                {
                    match.CpuPass(this);
                    aiDecisionCooldown = 1.25f;
                    return;
                }
            }
        }

        var offset = target - transform.position;
        offset.y = 0f;
        if (offset.magnitude > 0.35f)
        {
            Move(offset.normalized, deltaTime, speed / 5.3f);
        }
        else
        {
            Stamina = Mathf.Clamp(Stamina + deltaTime * 0.5f, 0f, 100f);
        }
    }

    private void Move(Vector2 axis, float deltaTime, float speedMultiplier)
    {
        var direction = new Vector3(axis.x, 0f, axis.y);
        if (direction.sqrMagnitude > 1f)
        {
            direction.Normalize();
        }

        transform.position += direction * (5.3f * speedMultiplier * deltaTime);
        transform.position = new Vector3(
            Mathf.Clamp(transform.position.x, -50f, 50f),
            0f,
            Mathf.Clamp(transform.position.z, -32f, 32f));

        if (direction.sqrMagnitude > 0.01f)
        {
            transform.rotation = Quaternion.LookRotation(direction, Vector3.up);
        }
    }

    private static GameObject CreatePiece(
        PrimitiveType type,
        string pieceName,
        Transform parent,
        Vector3 localPosition,
        Vector3 localScale,
        Material material)
    {
        var piece = GameObject.CreatePrimitive(type);
        piece.name = pieceName;
        piece.transform.SetParent(parent, false);
        piece.transform.localPosition = localPosition;
        piece.transform.localScale = localScale;
        var collider = piece.GetComponent<Collider>();
        if (collider != null)
        {
            Object.Destroy(collider);
        }

        var renderer = piece.GetComponent<Renderer>();
        renderer.sharedMaterial = material;
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
        return piece;
    }
}
