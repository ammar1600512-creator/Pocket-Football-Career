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
        var stand = MakeMaterial(new Color(0.07f, 0.12f, 0.11f));
        var seatA = MakeMaterial(new Color(0.73f, 0.78f, 0.66f));
        var seatB = MakeMaterial(new Color(0.74f, 0.24f, 0.16f));
        CreateCube("North grandstand", new Vector3(0f, 5.6f, 40f), new Vector3(112f, 11f, 12f), stand, false);
        CreateCube("South grandstand", new Vector3(0f, 5.6f, -40f), new Vector3(112f, 11f, 12f), stand, false);
        CreateCube("West stand", new Vector3(-59f, 5.6f, 0f), new Vector3(11f, 11f, 68f), stand, false);
        CreateCube("East stand", new Vector3(59f, 5.6f, 0f), new Vector3(11f, 11f, 68f), stand, false);

        for (var row = 0; row < 5; row++)
        {
            for (var column = 0; column < 26; column++)
            {
                var x = -49f + column * 3.9f;
                var y = 1.4f + row * 1.55f;
                var material = (row + column) % 6 == 0 ? seatB : seatA;
                CreateCrowdSeat(new Vector3(x, y, 40f + (row % 2) * 0.5f), material);
                CreateCrowdSeat(new Vector3(x, y, -40f - (row % 2) * 0.5f), material);
            }
        }

        for (var row = 0; row < 5; row++)
        {
            for (var column = 0; column < 12; column++)
            {
                var z = -29f + column * 5.2f;
                var y = 1.4f + row * 1.55f;
                CreateCrowdSeat(new Vector3(-59f, y, z), (row + column) % 5 == 0 ? seatB : seatA);
                CreateCrowdSeat(new Vector3(59f, y, z), (row + column) % 5 == 0 ? seatB : seatA);
            }
        }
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
        seat.GetComponent<Renderer>().sharedMaterial = material;
        var collider = seat.GetComponent<Collider>();
        if (collider != null) Object.Destroy(collider);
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
