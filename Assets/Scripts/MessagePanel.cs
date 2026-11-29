using System;
using UnityEngine;
using UnityEngine.UI;

// 글 한 장 + 버튼 하나짜리 화면. 업무 지시문과 스테이지 결과 화면에 쓴다.
public class MessagePanel : MonoBehaviour
{
    public GameObject panel;
    public Text body, buttonLabel;
    [Tooltip("있으면 글의 \\f 뒤를 오른쪽 단에 쓴다 (업무 지시문)")]
    public Text side;
    int maxSize;

    Action onButton;
    bool hideOnPress;

    void Awake()
    {
        // 글이 길면 영역 안에 들어가도록 글씨를 줄임. 최대 크기는 Inspector의 Font Size
        maxSize = body.fontSize;
        foreach (var t in new[] { body, side })
        {
            if (t == null) continue;
            t.resizeTextForBestFit = true;
            t.resizeTextMaxSize = maxSize;
            t.resizeTextMinSize = 16;
        }
        panel.SetActive(false);
    }

    // hideOnPress=false: 버튼을 눌러도 바로 닫지 않음 (페이드가 덮은 뒤 Hide로 닫기)
    public void Show(string text, string button, Action action, bool hideOnPress = true)
    {
        var parts = text.Split('\f');
        if (side == null) body.text = string.Join("\n\n", parts);
        else { body.text = parts[0]; side.text = parts.Length > 1 ? parts[1] : ""; }
        buttonLabel.text = button;
        onButton = action;
        this.hideOnPress = hideOnPress;
        panel.SetActive(true);
        FitSize();
    }

    // 두 단의 글씨 크기를 맞춘다: 각자 들어가는 크기 중 작은 쪽으로
    void FitSize()
    {
        if (side == null) return;
        Canvas.ForceUpdateCanvases();
        body.resizeTextMaxSize = side.resizeTextMaxSize = Mathf.Min(Fit(body), Fit(side));
    }

    int Fit(Text t)
    {
        var g = new TextGenerator();
        var settings = t.GetGenerationSettings(t.rectTransform.rect.size);
        settings.resizeTextMaxSize = maxSize;
        g.Populate(t.text, settings);
        return g.fontSizeUsedForBestFit;
    }

    public void Press()
    {
        var action = onButton;
        onButton = null; // 열어 둔 채 페이드 중에 다시 눌러도 두 번 실행되지 않게
        if (hideOnPress) panel.SetActive(false);
        action?.Invoke();
    }

    public void Hide() => panel.SetActive(false);
}
