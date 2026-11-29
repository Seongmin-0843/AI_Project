using UnityEngine;
using UnityEngine.EventSystems;

// 설정 화면 한 줄: 마우스를 올리거나 줄 안의 버튼·슬라이더가 선택되면 배경 강조를 서서히 켠다.
public class RowHighlight : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Tooltip("강조할 때 켜질 그래픽 묶음 (배경 그라데이션 + 왼쪽 금색 막대)")]
    public CanvasGroup highlight;
    public float speed = 8f;
    bool hovered;

    void OnDisable()
    {
        hovered = false;
        if (highlight != null) highlight.alpha = 0f;
    }

    void Update()
    {
        if (highlight == null) return;
        var selected = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
        bool on = hovered || (selected != null && selected.transform.IsChildOf(transform));
        highlight.alpha = Mathf.MoveTowards(highlight.alpha, on ? 1f : 0f, Time.unscaledDeltaTime * speed);
    }

    public void OnPointerEnter(PointerEventData e) => hovered = true;
    public void OnPointerExit(PointerEventData e) => hovered = false;
}
