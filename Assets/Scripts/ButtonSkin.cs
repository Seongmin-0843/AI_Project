using UnityEngine;
using UnityEngine.UI;

// 기본 UI로 만든 버튼에 버튼 그림(Resources/Portraits/Button, 2172x724)을 입힌다.
// 투명 여백을 뺀 판 부분을 9-slice로 늘려 모서리·양끝 점은 그대로, 가운데만 늘어난다.
// 테두리 굵기는 버튼 높이에 맞춰 바뀐다 (그림 판 높이 364px = 버튼 높이).
// 따로 그림이 있는 버튼(단말기·복원 창·결과 화면·일시 정지·설정 등)에는 쓰지 않는다.
[RequireComponent(typeof(Image))]
public class ButtonSkin : MonoBehaviour
{
    const float PlateHeight = 364f;
    static readonly Color Ink = new Color(0.12f, 0.11f, 0.1f);
    static Sprite sprite;

    public static void Apply(Transform button)
    {
        if (button == null || button.GetComponent<ButtonSkin>() != null) return;
        if (sprite == null)
        {
            var tex = Resources.Load<Texture2D>("Portraits/Button");
            if (tex == null) { Debug.LogError("버튼 그림이 없음: Resources/Portraits/Button"); return; }
            sprite = Sprite.Create(tex, new Rect(36f, 183f, 2101f, 364f), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(130f, 100f, 130f, 100f));
        }
        var image = button.GetComponent<Image>();
        image.sprite = sprite;
        image.type = Image.Type.Sliced;
        image.color = Color.white;
        foreach (var t in button.GetComponentsInChildren<Text>(true)) t.color = Ink; // 밝은 종이 판이라 글씨는 진하게
        button.gameObject.AddComponent<ButtonSkin>().Fit();
    }

    void OnRectTransformDimensionsChange() => Fit();

    void Fit()
    {
        float h = ((RectTransform)transform).rect.height;
        if (h > 1f) GetComponent<Image>().pixelsPerUnitMultiplier = PlateHeight / h;
    }
}
