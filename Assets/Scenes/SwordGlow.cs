using UnityEngine;

public class SwordGlow : MonoBehaviour
{
    private Material mat;
    public Color glowColor = Color.cyan;
    public float glowSpeed = 2f;
    public float minIntensity = 0.5f;
    public float maxIntensity = 3f;

    void Start()
    {
        mat = GetComponent<MeshRenderer>().material;
        mat.EnableKeyword("_EMISSION");
    }

    void Update()
    {
        float intensity = Mathf.Lerp(minIntensity, maxIntensity, (Mathf.Sin(Time.time * glowSpeed) + 1) / 2);
        mat.SetColor("_EmissionColor", glowColor * intensity);
    }
}
