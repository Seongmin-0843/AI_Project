using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// 서명란: 마우스를 누른 채 끌면 그 자리에 잉크 선이 그려진다. 같은 오브젝트의 RawImage에 그린다.
// 그림 크기(texWidth×texHeight)는 서명란 비율에 맞춘다 — 칸이 커지거나 작아져도 그림은 칸에 맞춰 늘어난다.
[RequireComponent(typeof(RawImage))]
public class SignaturePad : MonoBehaviour, IPointerDownHandler, IDragHandler
{
    public Color ink = new Color(0.08f, 0.08f, 0.14f, 1f);
    [Tooltip("펜 굵기 (그림 픽셀, 반지름)")]
    public float penRadius = 3.5f;
    public int texWidth = 1200, texHeight = 144;

    public bool HasInk { get; private set; }
    public System.Action Started; // 서명란을 누르기 시작할 때 (안내 문구 숨김 등)

    Texture2D tex;
    Color32[] px;
    Vector2 last;

    public void Clear()
    {
        if (tex == null)
        {
            tex = new Texture2D(texWidth, texHeight, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            px = new Color32[texWidth * texHeight];
            GetComponent<RawImage>().texture = tex;
        }
        System.Array.Clear(px, 0, px.Length);
        tex.SetPixels32(px);
        tex.Apply();
        HasInk = false;
    }

    public void OnPointerDown(PointerEventData e)
    {
        if (tex == null || !ToTex(e, out last)) return;
        Started?.Invoke();
        Line(last, last);
    }

    public void OnDrag(PointerEventData e)
    {
        if (tex == null || !ToTex(e, out var p)) return;
        Line(last, p);
        last = p;
    }

    bool ToTex(PointerEventData e, out Vector2 p)
    {
        var rt = (RectTransform)transform;
        p = default;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rt, e.position, e.pressEventCamera, out var local)) return false;
        var r = rt.rect;
        p = new Vector2((local.x - r.xMin) / r.width * texWidth, (local.y - r.yMin) / r.height * texHeight);
        return true;
    }

    // a → b 사이를 1픽셀 간격으로 동그란 펜 자국을 찍는다
    void Line(Vector2 a, Vector2 b)
    {
        int steps = Mathf.Max(1, Mathf.CeilToInt(Vector2.Distance(a, b)));
        for (int i = 0; i <= steps; i++) Dot(Vector2.Lerp(a, b, (float)i / steps));
        tex.SetPixels32(px);
        tex.Apply();
        HasInk = true;
    }

    void Dot(Vector2 c)
    {
        int r = Mathf.CeilToInt(penRadius);
        Color32 col = ink;
        for (int y = (int)c.y - r; y <= (int)c.y + r; y++)
        for (int x = (int)c.x - r; x <= (int)c.x + r; x++)
        {
            if (x < 0 || y < 0 || x >= texWidth || y >= texHeight) continue;
            if ((x - c.x) * (x - c.x) + (y - c.y) * (y - c.y) <= penRadius * penRadius) px[y * texWidth + x] = col;
        }
    }
}
