using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// 타이틀 메뉴 한 줄: 마우스를 올리거나 키보드·패드로 선택하면 왼쪽에 금색 선이 그어지고 글자가 금색이 된다.
// 선은 글자 바깥(왼쪽)에 있어서 나타나도 글자가 밀리지 않는다.
public class MenuLineHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
{
    public Text label;
    [Tooltip("왼쪽 금색 선. 피벗이 오른쪽(1, 0.5)이라 오른쪽에서 왼쪽으로 그어진다")]
    public RectTransform line;
    public Color normalColor = new Color32(0xC9, 0xCD, 0xD6, 0xFF);
    public Color hoverColor = new Color32(0xF3, 0xD9, 0xAE, 0xFF);
    public Color disabledColor = new Color32(0x6A, 0x70, 0x7C, 0xFF);
    public float speed = 8f;

    Selectable selectable;
    bool hovered, selected;
    float amount; // 0 = 평소, 1 = 강조

    void Awake()
    {
        selectable = GetComponent<Selectable>();
        if (line != null) line.localScale = new Vector3(0f, 1f, 1f);
    }

    void OnDisable()
    {
        hovered = selected = false;
        amount = 0f;
        Refresh();
    }

    void Update()
    {
        bool interactable = selectable == null || selectable.IsInteractable();
        float target = interactable && (hovered || selected) ? 1f : 0f;
        amount = Mathf.MoveTowards(amount, target, Time.unscaledDeltaTime * speed);
        Refresh();
    }

    void Refresh()
    {
        bool interactable = selectable == null || selectable.IsInteractable();
        float eased = 1f - (1f - amount) * (1f - amount);
        if (line != null) line.localScale = new Vector3(eased, 1f, 1f);
        if (label != null) label.color = interactable ? Color.Lerp(normalColor, hoverColor, amount) : disabledColor;
    }

    public void OnPointerEnter(PointerEventData e) => hovered = true;

    public void OnPointerExit(PointerEventData e)
    {
        hovered = false;
        // 마우스가 벗어나면 선택도 풀어서 강조가 남지 않게 함
        if (EventSystem.current != null && EventSystem.current.currentSelectedGameObject == gameObject)
            EventSystem.current.SetSelectedGameObject(null);
    }

    public void OnSelect(BaseEventData e) => selected = true;
    public void OnDeselect(BaseEventData e) => selected = false;
}
