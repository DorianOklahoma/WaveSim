using System;
using UnityEngine;

public class Wave : MonoBehaviour
{
    public enum WaveType { Bell, Perlin }

    [SerializeField] private bool on = true;
    public WaveType type = WaveType.Bell;

    public float maxHeight = 1f;
    public float speed = 1f;
    public Vector2 offset = Vector2.zero;
    public Vector2 scale = Vector2.one;

    [Header("Perlin Noise Settings")]
    public float perlinFrequency = 0.5f;
    public float perlinSpeedMultiplier = 1f;

    public float GetHeight(float x, float y)
    {
        if (!on) return 0f;

        switch (type)
        {
            case WaveType.Bell:
                return GetBellHeight(x, y);
            case WaveType.Perlin:
                return GetPerlinHeight(x, y);
            default:
                return 0f;
        }
    }

    public float GetBellHeight(float x, float y)
    {
        Vector2 sinWave = new Vector2(
            Mathf.Sin(x / scale.x + X + Time.time * speed),
            Mathf.Sin(y / scale.y + Y + Time.time * speed)
        );

        return maxHeight * 0.5f * (sinWave.x + sinWave.y);
    }

    public float GetPerlinHeight(float x, float y)
    {
        float px = (x / scale.x + X) * perlinFrequency + Time.time * speed * perlinSpeedMultiplier;
        float py = (y / scale.y + Y) * perlinFrequency + Time.time * speed * perlinSpeedMultiplier;

        float noise = Mathf.PerlinNoise(px, py);

        return maxHeight * (noise * 2f - 1f);
    }

    private float X => -transform.position.x / scale.x + offset.x;
    private float Y => -transform.position.z / scale.y + offset.y;
}