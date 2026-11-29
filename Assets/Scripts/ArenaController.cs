using System;
using UnityEngine;

[Serializable]
public class ArenaData
{
    public GameMode mode;
    public Material planeMaterial;
    public Material skyboxMaterial;
}

public class ArenaController : MonoBehaviour
{
    [Header("Arena")]
    [SerializeField] private Renderer planeRenderer;

    [Header("Mode Arenas")]
    [SerializeField] private ArenaData[] arenas;

    private void Start()
    {
        ApplyArena(GameSession.SelectedMode);
    }

    public void ApplyArena(GameMode mode)
    {
        foreach (ArenaData arena in arenas)
        {
            if (arena.mode != mode)
                continue;

            if (planeRenderer != null &&
                arena.planeMaterial != null)
            {
                planeRenderer.sharedMaterial =
                    arena.planeMaterial;
            }

            if (arena.skyboxMaterial != null)
            {
                RenderSettings.skybox =
                    arena.skyboxMaterial;
            }

            return;
        }

        Debug.LogWarning($"No arena configured for {mode}");
    }
}