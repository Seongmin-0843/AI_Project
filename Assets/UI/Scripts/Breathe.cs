using UnityEngine;
using UnityEngine.UI;

// 그래픽의 투명도를 천천히 오르내리게 한다 (타이틀 계단 쪽 불빛).
public class Breathe : MonoBehaviour
{
    public Graphic target;
    public float period = 4.5f;
    [Range(0f, 1f)] public float minAlpha = 0.55f;
    float baseAlpha;

    void Awake()
    {
        if (target == null) target = GetComponent<Graphic>();
        baseAlpha = target.color.a;
    }

    void Update()
    {
        float t = 0.5f - 0.5f * Mathf.Cos(Time.unscaledTime * Mathf.PI * 2f / period); // 0 ~ 1
        var c = target.color;
        c.a = baseAlpha * Mathf.Lerp(minAlpha, 1f, t);
        target.color = c;
    }
}
