using System;
using UnityEngine;
using UnityEngine.UI;

// ‹ 값 › 형태의 선택 칸. 화살표를 누르면 다음·이전 값으로 돌아간다 (끝에서 처음으로 이어짐).
public class OptionSelector : MonoBehaviour
{
    public Button prevButton, nextButton;
    public Text valueText;

    public string[] options = new string[0];
    public int Index { get; private set; }
    public event Action<int> Changed;

    void Awake()
    {
        prevButton.onClick.AddListener(() => Step(-1));
        nextButton.onClick.AddListener(() => Step(1));
    }

    public void SetOptions(string[] newOptions, int index)
    {
        options = newOptions;
        SetIndex(index);
    }

    public void SetIndex(int index)
    {
        if (options.Length == 0) return;
        Index = ((index % options.Length) + options.Length) % options.Length;
        valueText.text = options[Index];
    }

    public void Step(int delta)
    {
        SetIndex(Index + delta);
        Changed?.Invoke(Index);
    }
}
