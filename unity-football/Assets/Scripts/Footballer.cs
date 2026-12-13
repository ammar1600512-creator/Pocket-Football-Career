using System.Collections.Generic;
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
    private Transform leftArm;
    private Transform rightArm;
    private Transform leftLeg;
    private Transform rightLeg;
    private static readonly Dictionary<int, Material> FaceMaterials = new Dictionary<int, Material>();
    private static readonly Color[] SkinTones =
    {
        new Color(0.96f, 0.78f, 0.61f),
        new Color(0.78f, 0.51f, 0.35f),
        new Color(0.48f, 0.29f, 0.20f),
        new Color(0.90f, 0.66f, 0.46f),
        new Color(0.64f, 0.40f, 0.28f),
        new Color(0.84f, 0.60f, 0.43f)
    };
    private static readonly Color[] HairTones =
    {
        new Color(0.12f, 0.09f, 0.07f),
        new Color(0.28f, 0.16f, 0.09f),
        new Color(0.48f, 0.30f, 0.16f),
        new Color(0.08f, 0.08f, 0.08f),
        new Color(0.66f, 0.47f, 0.23f)
    };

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

        var profile = (shirtNumber * 2 + (team == FootballTeam.Northside ? 0 : 3)) % SkinTones.Length;
        var skin = GetSharedMaterial(SkinTones[profile]);
        var hair = GetSharedMaterial(HairTones[(profile + shirtNumber) % HairTones.Length]);
        var dark = GetSharedMaterial(new Color(0.075f, 0.06f, 0.055f));
        var eyeWhite = GetSharedMaterial(new Color(0.96f, 0.93f, 0.84f));
        var mouth = GetSharedMaterial(new Color(0.25f, 0.08f, 0.07f));

        CreatePiece(PrimitiveType.Capsule, "Shirt", transform, new Vector3(0f, 0.94f, 0f), new Vector3(0.62f, 0.77f, 0.38f), kit);
        CreatePiece(PrimitiveType.Cube, "Shorts", transform, new Vector3(-0.08f, 0.58f, 0f), new Vector3(0.39f, 0.25f, 0.46f), trim);
        CreatePiece(PrimitiveType.Sphere, "Face", transform, new Vector3(0f, 1.93f, 0f), new Vector3(0.37f, 0.39f, 0.37f), skin);
        leftArm = CreatePiece(PrimitiveType.Capsule, "Left arm", transform, new Vector3(-0.27f, 1.0f, -0.37f), new Vector3(0.16f, 0.42f, 0.16f), kit).transform;
        rightArm = CreatePiece(PrimitiveType.Capsule, "Right arm", transform, new Vector3(-0.27f, 1.0f, 0.37f), new Vector3(0.16f, 0.42f, 0.16f), kit).transform;
        leftLeg = CreatePiece(PrimitiveType.Capsule, "Left leg", transform, new Vector3(-0.24f, 0.5f, -0.14f), new Vector3(0.19f, 0.49f, 0.19f), trim).transform;
        rightLeg = CreatePiece(PrimitiveType.Capsule, "Right leg", transform, new Vector3(-0.24f, 0.5f, 0.14f), new Vector3(0.19f, 0.49f, 0.19f), trim).transform;

        CreatePiece(PrimitiveType.Sphere, "Left ear", transform, new Vector3(-0.17f, 1.93f, 0f), new Vector3(0.09f, 0.12f, 0.11f), skin);
        CreatePiece(PrimitiveType.Sphere, "Right ear", transform, new Vector3(0.17f, 1.93f, 0f), new Vector3(0.09f, 0.12f, 0.11f), skin);
        CreatePiece(PrimitiveType.Sphere, "Left eye", transform, new Vector3(-0.075f, 1.98f, 0.171f), new Vector3(0.065f, 0.052f, 0.03f), eyeWhite);
        CreatePiece(PrimitiveType.Sphere, "Right eye", transform, new Vector3(0.075f, 1.98f, 0.171f), new Vector3(0.065f, 0.052f, 0.03f), eyeWhite);
        CreateDetail(PrimitiveType.Sphere, "Left pupil", transform, new Vector3(-0.07f, 1.98f, 0.195f), new Vector3(0.027f, 0.032f, 0.014f), dark);
        CreateDetail(PrimitiveType.Sphere, "Right pupil", transform, new Vector3(0.08f, 1.98f, 0.195f), new Vector3(0.027f, 0.032f, 0.014f), dark);
        CreateDetail(PrimitiveType.Cube, "Left brow", transform, new Vector3(-0.075f, 2.045f, 0.17f), new Vector3(0.075f, 0.018f, 0.024f), hair);
        CreateDetail(PrimitiveType.Cube, "Right brow", transform, new Vector3(0.075f, 2.045f, 0.17f), new Vector3(0.075f, 0.018f, 0.024f), hair);
        CreateDetail(PrimitiveType.Sphere, "Nose", transform, new Vector3(0f, 1.91f, 0.19f), new Vector3(0.052f, 0.075f, 0.05f), skin);
        CreateDetail(PrimitiveType.Cube, "Mouth", transform, new Vector3(0f, 1.82f, 0.18f), new Vector3(0.095f, 0.018f, 0.025f), mouth);

        var hairstyle = (profile + shirtNumber) % 4;
        if (hairstyle != 0)
        {
            CreatePiece(PrimitiveType.Sphere, "Hair", transform, new Vector3(0f, 2.09f, -0.005f), new Vector3(0.34f, 0.14f, 0.35f), hair);
            if (hairstyle == 2)
            {
                CreateDetail(PrimitiveType.Sphere, "Hair curl left", transform, new Vector3(-0.18f, 2.05f, 0.03f), new Vector3(0.12f, 0.12f, 0.14f), hair);
                CreateDetail(PrimitiveType.Sphere, "Hair curl right", transform, new Vector3(0.18f, 2.05f, 0.03f), new Vector3(0.12f, 0.12f, 0.14f), hair);
            }
        }
        if ((shirtNumber + profile) % 5 == 0)
        {
            CreateDetail(PrimitiveType.Cube, "Headband", transform, new Vector3(0f, 2.015f, 0.08f), new Vector3(0.31f, 0.055f, 0.27f), trim);
        }

        CreatePiece(PrimitiveType.Cube, "Shirt stripe", transform, new Vector3(0f, 0.98f, 0.188f), new Vector3(0.045f, 0.62f, 0.018f), trim);
        CreatePiece(PrimitiveType.Cube, "Left boot", transform, new Vector3(0.02f, 0.09f, -0.14f), new Vector3(0.34f, 0.13f, 0.18f), dark);
        CreatePiece(PrimitiveType.Cube, "Right boot", transform, new Vector3(0.02f, 0.09f, 0.14f), new Vector3(0.34f, 0.13f, 0.18f), dark);
        CreateShirtNumber();
        transform.position = homePosition;
    }

    public void Tick(float deltaTime, bool controlled, Vector2 moveAxis, bool sprinting)
    {
        tackleCooldown = Mathf.Max(0f, tackleCooldown - deltaTime);
        aiDecisionCooldown = Mathf.Max(0f, aiDecisionCooldown - deltaTime);

        var previousPosition = transform.position;
        if (controlled)
        {
            var speedBoost = sprinting && Stamina > 1f ? 1.55f : 1f;
            Move(moveAxis, deltaTime, speedBoost);
            Stamina = Mathf.Clamp(Stamina + (sprinting && moveAxis.sqrMagnitude > 0.05f ? -deltaTime * 5.8f : deltaTime * 0.8f), 0f, 100f);
        }
        else TickCpu(deltaTime);

        AnimateLocomotion(Vector3.Distance(previousPosition, transform.position) / Mathf.Max(deltaTime, 0.001f));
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

    private void AnimateLocomotion(float speed)
    {
        var runAmount = Mathf.Clamp01(speed / 4.6f);
        var stride = Mathf.Sin(Time.time * (8f + runAmount * 5f)) * 31f * runAmount;
        var armStride = -stride * 0.72f;
        if (leftLeg != null) leftLeg.localRotation = Quaternion.Euler(stride, 0f, 0f);
        if (rightLeg != null) rightLeg.localRotation = Quaternion.Euler(-stride, 0f, 0f);
        if (leftArm != null) leftArm.localRotation = Quaternion.Euler(armStride, 0f, 0f);
        if (rightArm != null) rightArm.localRotation = Quaternion.Euler(-armStride, 0f, 0f);
    }

    private void CreateShirtNumber()
    {
        var label = new GameObject("Shirt number");
        label.transform.SetParent(transform, false);
        label.transform.localPosition = new Vector3(0f, 1.0f, -0.198f);
        label.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
        var text = label.AddComponent<TextMesh>();
        text.text = ShirtNumber.ToString("00");
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = 42;
        text.characterSize = 0.075f;
        text.anchor = TextAnchor.MiddleCenter;
        text.alignment = TextAlignment.Center;
        text.color = Team == FootballTeam.Northside ? new Color(0.09f, 0.17f, 0.12f) : Color.white;
        text.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    }

    private static GameObject CreateDetail(
        PrimitiveType type,
        string pieceName,
        Transform parent,
        Vector3 localPosition,
        Vector3 localScale,
        Material material)
    {
        var detail = CreatePiece(type, pieceName, parent, localPosition, localScale, material);
        var renderer = detail.GetComponent<Renderer>();
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.receiveShadows = false;
        return detail;
    }

    private static Material GetSharedMaterial(Color color)
    {
        var key = color.GetHashCode();
        if (FaceMaterials.TryGetValue(key, out var cached)) return cached;
        var shader = Shader.Find("Standard");
        if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit");
        var material = new Material(shader) { color = color };
        FaceMaterials.Add(key, material);
        return material;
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
