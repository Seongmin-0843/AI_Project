using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// 버튼에 마우스를 올리거나 선택하면 지정한 그래픽들의 색을 바꾼다 (설정 화면 버튼·화살표용).
public class HoverColors : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
{
    [Serializable]
    public struct Entry
    {
        public Graphic graphic;
        public Color normal, hover;
    }

    public Entry[] entries = new Entry[0];
    bool hovered, selected;

    void OnEnable() => Apply();

    void OnDisable()
    {
        hovered = selected = false;
        Apply();
    }

    void Apply()
    {
        bool on = hovered || selected;
        foreach (var e in entries)
            if (e.graphic != null) e.graphic.color = on ? e.hover : e.normal;
    }

    public void OnPointerEnter(PointerEventData e) { hovered = true; Apply(); }
    public void OnPointerExit(PointerEventData e) { hovered = false; Apply(); }
    public void OnSelect(BaseEventData e) { selected = true; Apply(); }
    public void OnDeselect(BaseEventData e) { selected = false; Apply(); }
}
