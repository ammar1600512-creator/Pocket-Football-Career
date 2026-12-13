using UnityEngine;

public class FootballStadiumBuilder
{
    public Material HomeKit { get; private set; }
    public Material AwayKit { get; private set; }
    public Material HomeTrim { get; private set; }
    public Material AwayTrim { get; private set; }
    public Material KeeperKit { get; private set; }
    public Material BallMaterial { get; private set; }

    private Material grass;
    private Material grassStripe;
    private Material lineMaterial;

    public void Build()
    {
        grass = MakeMaterial(new Color(0.08f, 0.31f, 0.15f));
        grassStripe = MakeMaterial(new Color(0.10f, 0.36f, 0.17f));
        lineMaterial = MakeMaterial(new Color(0.86f, 0.91f, 0.79f));
        HomeKit = MakeMaterial(new Color(0.88f, 0.93f, 0.82f));
        AwayKit = MakeMaterial(new Color(0.76f, 0.15f, 0.13f));
        HomeTrim = MakeMaterial(new Color(0.10f, 0.19f, 0.13f));
        AwayTrim = MakeMaterial(new Color(0.96f, 0.75f, 0.60f));
        KeeperKit = MakeMaterial(new Color(0.93f, 0.70f, 0.17f));
        BallMaterial = MakeMaterial(new Color(0.94f, 0.95f, 0.86f));
        CreatePitch();
        CreateGoals();
        CreateStands();
        CreateFloodlights();
    }

    private void CreatePitch()
    {
        CreateCube("Playing surface", new Vector3(0f, -0.18f, 0f), new Vector3(106f, 0.35f, 69f), grass, true);
        for (var i = 0; i < 10; i++)
        {
            var x = -47.7f + i * 10.6f;
            CreateCube("Mowed stripe", new Vector3(x, 0.005f, 0f), new Vector3(5.3f, 0.012f, 67.8f), i % 2 == 0 ? grassStripe : grass, false);
        }

        DrawLine(new Vector3(-52.5f, 0.03f, -34f), new Vector3(52.5f, 0.03f, -34f), 0.12f);
        DrawLine(new Vector3(52.5f, 0.03f, -34f), new Vector3(52.5f, 0.03f, 34f), 0.12f);
        DrawLine(new Vector3(52.5f, 0.03f, 34f), new Vector3(-52.5f, 0.03f, 34f), 0.12f);
        DrawLine(new Vector3(-52.5f, 0.03f, 34f), new Vector3(-52.5f, 0.03f, -34f), 0.12f);
        DrawLine(new Vector3(0f, 0.04f, -34f), new Vector3(0f, 0.04f, 34f), 0.12f);
        DrawCircle(new Vector3(0f, 0.04f, 0f), 9.15f, 64);
        CreateCube("Center spot", new Vector3(0f, 0.05f, 0f), new Vector3(0.36f, 0.025f, 0.36f), lineMaterial, false);
        DrawBox(new Vector3(-44.25f, 0.04f, 0f), 16.5f, 40.3f);
        DrawBox(new Vector3(44.25f, 0.04f, 0f), 16.5f, 40.3f);
        DrawBox(new Vector3(-49.75f, 0.04f, 0f), 5.5f, 18.3f);
        DrawBox(new Vector3(49.75f, 0.04f, 0f), 5.5f, 18.3f);
    }

    private void CreateGoals()
    {
        var postMaterial = MakeMaterial(Color.white);
        foreach (var sign in new[] { -1f, 1f })
        {
            var x = sign * 52.6f;
            CreateCube("Goal post", new Vector3(x, 1.22f, -3.66f), new Vector3(0.22f, 2.44f, 0.22f), postMaterial, false);
            CreateCube("Goal post", new Vector3(x, 1.22f, 3.66f), new Vector3(0.22f, 2.44f, 0.22f), postMaterial, false);
            CreateCube("Goal crossbar", new Vector3(x, 2.44f, 0f), new Vector3(0.22f, 0.22f, 7.54f), postMaterial, false);
            CreateCube("Goal net back", new Vector3(x + sign * 3.1f, 1.18f, 0f), new Vector3(0.12f, 2.3f, 7.4f), lineMaterial, false);
        }
    }

    private void CreateStands()
    {
        var shell = MakeMaterial(new Color(0.055f, 0.09f, 0.085f));
        var terrace = MakeMaterial(new Color(0.15f, 0.22f, 0.18f));
        var canopy = MakeMaterial(new Color(0.10f, 0.15f, 0.14f));
        var crowd = new[]
        {
            MakeMaterial(new Color(0.78f, 0.83f, 0.69f)),
            MakeMaterial(new Color(0.20f, 0.43f, 0.26f)),
            MakeMaterial(new Color(0.72f, 0.22f, 0.17f)),
            MakeMaterial(new Color(0.88f, 0.64f, 0.22f)),
            MakeMaterial(new Color(0.15f, 0.20f, 0.18f))
        };

        CreateCube("North grandstand shell", new Vector3(0f, 4.8f, 50.5f), new Vector3(116f, 9.6f, 7f), shell, false);
        CreateCube("South grandstand shell", new Vector3(0f, 4.8f, -50.5f), new Vector3(116f, 9.6f, 7f), shell, false);
        CreateCube("West grandstand shell", new Vector3(-66.5f, 4.8f, 0f), new Vector3(7f, 9.6f, 76f), shell, false);
        CreateCube("East grandstand shell", new Vector3(66.5f, 4.8f, 0f), new Vector3(7f, 9.6f, 76f), shell, false);

        for (var row = 0; row < 6; row++)
        {
            var rowZ = 35.5f + row * 1.55f;
            var rowY = 1.45f + row * 1.12f;
            foreach (var sign in new[] { -1f, 1f })
            {
                var z = rowZ * sign;
                CreateCube("North-south terrace", new Vector3(0f, rowY + 0.35f, z + sign * 0.95f), new Vector3(114f, 0.85f, 1.9f), terrace, false);
                for (var column = 0; column < 31; column++)
                {
                    var x = -48f + column * 3.2f;
                    var paletteIndex = (row * 7 + column * 3 + (sign > 0 ? 1 : 0)) % crowd.Length;
                    CreateCrowdSeat(new Vector3(x, rowY + 0.62f, z), crowd[paletteIndex]);
                }
            }
        }

        for (var row = 0; row < 6; row++)
        {
            var rowX = 53.7f + row * 1.55f;
            var rowY = 1.45f + row * 1.12f;
            foreach (var sign in new[] { -1f, 1f })
            {
                var x = rowX * sign;
                CreateCube("End stand terrace", new Vector3(x + sign * 0.95f, rowY + 0.35f, 0f), new Vector3(1.9f, 0.85f, 72f), terrace, false);
                for (var column = 0; column < 15; column++)
                {
                    var z = -30f + column * 4.3f;
                    var paletteIndex = (row * 5 + column * 2 + (sign > 0 ? 2 : 0)) % crowd.Length;
                    CreateCrowdSeat(new Vector3(x, rowY + 0.62f, z), crowd[paletteIndex]);
                }
            }
        }

        CreateRoof(canopy, shell);
        CreateStadiumScoreboards(shell);
        CreateLedBoards();
        CreateCube("North players tunnel", new Vector3(0f, 1.4f, 36.8f), new Vector3(5.8f, 2.8f, 2.6f), shell, false);
        CreateCube("South players tunnel", new Vector3(0f, 1.4f, -36.8f), new Vector3(5.8f, 2.8f, 2.6f), shell, false);
    }

    private void CreateRoof(Material canopy, Material support)
    {
        foreach (var sign in new[] { -1f, 1f })
        {
            var z = sign * 46.8f;
            CreateCube("Grandstand roof", new Vector3(0f, 15.4f, z), new Vector3(118f, 0.8f, 11f), canopy, false);
            CreateBeam(new Vector3(-58f, 14.2f, z - sign * 4.5f), new Vector3(58f, 14.2f, z - sign * 4.5f), 0.48f, support);
            for (var x = -52f; x <= 52f; x += 26f)
            {
                CreateBeam(new Vector3(x, 8.5f, sign * 35.5f), new Vector3(x, 15.2f, z), 0.42f, support);
            }
        }

        foreach (var sign in new[] { -1f, 1f })
        {
            var x = sign * 63.5f;
            CreateCube("End stand roof", new Vector3(x, 15.4f, 0f), new Vector3(11f, 0.8f, 82f), canopy, false);
            CreateBeam(new Vector3(x - sign * 4.5f, 14.2f, -40f), new Vector3(x - sign * 4.5f, 14.2f, 40f), 0.48f, support);
            for (var z = -30f; z <= 30f; z += 20f)
            {
                CreateBeam(new Vector3(sign * 53f, 8.5f, z), new Vector3(x, 15.2f, z), 0.42f, support);
            }
        }
    }

    private void CreateStadiumScoreboards(Material frame)
    {
        foreach (var sign in new[] { -1f, 1f })
        {
            var z = sign * 46f;
            CreateCube("Stadium scoreboard", new Vector3(0f, 12.3f, z), new Vector3(20f, 4.5f, 0.7f), frame, false);
            var label = new GameObject("Touchline Cup sign");
            label.transform.position = new Vector3(0f, 12.35f, z - sign * 0.42f);
            label.transform.rotation = Quaternion.Euler(0f, sign > 0f ? 180f : 0f, 0f);
            var text = label.AddComponent<TextMesh>();
            text.text = "TOUCHLINE CUP\\nNORTHSIDE  v  REDHAVEN";
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = 42;
            text.characterSize = 0.115f;
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.color = new Color(0.85f, 0.95f, 0.68f);
            text.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }
    }

    private void CreateLedBoards()
    {
        var green = MakeEmissiveMaterial(new Color(0.39f, 0.92f, 0.36f));
        var warm = MakeEmissiveMaterial(new Color(0.98f, 0.67f, 0.20f));
        var red = MakeEmissiveMaterial(new Color(0.94f, 0.25f, 0.20f));
        var palette = new[] { green, warm, green, red };
        for (var side = -1; side <= 1; side += 2)
        {
            for (var index = 0; index < 14; index++)
            {
                var x = -48f + index * 7.4f;
                CreateCube("LED advertising board", new Vector3(x, 0.65f, side * 35f), new Vector3(7.0f, 1.1f, 0.34f), palette[index % palette.Length], false);
            }
        }
    }

    private void CreateBeam(Vector3 start, Vector3 end, float thickness, Material material)
    {
        var beam = CreateCube(
            "Roof support beam",
            (start + end) * 0.5f,
            new Vector3(thickness, thickness, Vector3.Distance(start, end)),
            material,
            false);
        beam.transform.rotation = Quaternion.LookRotation(end - start, Vector3.up);
    }

    private void CreateFloodlights()
    {
        var towerMaterial = MakeMaterial(new Color(0.21f, 0.28f, 0.24f));
        foreach (var x in new[] { -51f, 51f })
        {
            foreach (var z in new[] { -37f, 37f })
            {
                CreateCube("Floodlight tower", new Vector3(x, 16f, z), new Vector3(0.65f, 32f, 0.65f), towerMaterial, false);
                var lightObject = new GameObject("Floodlight");
                lightObject.transform.position = new Vector3(x, 30f, z);
                var pointLight = lightObject.AddComponent<Light>();
                pointLight.type = LightType.Point;
                pointLight.range = 72f;
                pointLight.intensity = 3.2f;
                pointLight.color = new Color(0.82f, 0.9f, 1f);
            }
        }
    }

    private void DrawBox(Vector3 center, float width, float depth)
    {
        DrawLine(center + new Vector3(-width / 2f, 0f, -depth / 2f), center + new Vector3(width / 2f, 0f, -depth / 2f), 0.12f);
        DrawLine(center + new Vector3(-width / 2f, 0f, depth / 2f), center + new Vector3(width / 2f, 0f, depth / 2f), 0.12f);
        DrawLine(center + new Vector3(-width / 2f, 0f, -depth / 2f), center + new Vector3(-width / 2f, 0f, depth / 2f), 0.12f);
        DrawLine(center + new Vector3(width / 2f, 0f, -depth / 2f), center + new Vector3(width / 2f, 0f, depth / 2f), 0.12f);
    }

    private void DrawCircle(Vector3 center, float radius, int segments)
    {
        for (var i = 0; i < segments; i++)
        {
            var a = i * Mathf.PI * 2f / segments;
            var b = (i + 1) * Mathf.PI * 2f / segments;
            var start = center + new Vector3(Mathf.Cos(a) * radius, 0f, Mathf.Sin(a) * radius);
            var end = center + new Vector3(Mathf.Cos(b) * radius, 0f, Mathf.Sin(b) * radius);
            DrawLine(start, end, 0.1f);
        }
    }

    private void DrawLine(Vector3 start, Vector3 end, float width)
    {
        var midpoint = (start + end) * 0.5f;
        var line = CreateCube("Pitch marking", midpoint, new Vector3(width, 0.025f, Vector3.Distance(start, end)), lineMaterial, false);
        line.transform.rotation = Quaternion.LookRotation(end - start, Vector3.up);
    }

    private static GameObject CreateCube(string name, Vector3 position, Vector3 scale, Material material, bool keepCollider)
    {
        var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.name = name;
        cube.transform.position = position;
        cube.transform.localScale = scale;
        cube.GetComponent<Renderer>().sharedMaterial = material;
        if (!keepCollider)
        {
            var collider = cube.GetComponent<Collider>();
            if (collider != null) Object.Destroy(collider);
        }

        return cube;
    }

    private static void CreateCrowdSeat(Vector3 position, Material material)
    {
        var seat = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        seat.name = "Crowd";
        seat.transform.position = position;
        seat.transform.localScale = new Vector3(0.42f, 0.48f, 0.38f);
        var renderer = seat.GetComponent<Renderer>();
        renderer.sharedMaterial = material;
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.receiveShadows = false;
        var collider = seat.GetComponent<Collider>();
        if (collider != null) Object.Destroy(collider);
    }

    private static Material MakeEmissiveMaterial(Color color)
    {
        var material = MakeMaterial(color);
        if (material.HasProperty("_EmissionColor"))
        {
            material.SetColor("_EmissionColor", color * 1.7f);
            material.EnableKeyword("_EMISSION");
        }

        return material;
    }

    private static Material MakeMaterial(Color color)
    {
        var shader = Shader.Find("Standard");
        if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit");
        var material = new Material(shader);
        material.color = color;
        return material;
    }
}
