using UnityEngine;

public static class FootballGameBootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void StartMatch()
    {
        if (Object.FindObjectOfType<FootballMatch>() != null)
        {
            return;
        }

        var matchRoot = new GameObject("Touchline Football Match");
        matchRoot.AddComponent<FootballMatch>();
    }
}
