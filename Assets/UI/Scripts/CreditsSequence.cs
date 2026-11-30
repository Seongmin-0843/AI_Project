using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// 엔딩 크레딧 연출: 배경이 서서히 밝아지고, 항목들이 정해진 시간에 하나씩 아래에서 떠오르며 나타난다.
// 연출 도중 아무 키나 클릭 → 남은 연출을 건너뛰고 전부 보여 줌.
// 연출이 끝난 뒤 [타이틀로 돌아가기] 또는 ESC·Enter·스페이스(패드는 A·B·Start) → 타이틀로.
// 각 항목의 시작 시간·길이는 Inspector의 Steps에서 바꾼다.
public class CreditsSequence : MonoBehaviour
{
    [Serializable]
    public class Step
    {
        public string note;                // Inspector에서 알아보기 위한 이름 (동작과 무관)
        public CanvasGroup target;
        [Tooltip("크레딧 시작 후 몇 초 뒤에 나타날지")]
        public float delay;
        [Tooltip("나타나는 데 걸리는 시간 (초)")]
        public float duration = 1.6f;
        [Tooltip("아래에서 떠오르는 거리 (px). 0이면 제자리에서 나타남")]
        public float rise = 28f;
        [Tooltip("켜면 떠오르는 대신 가로로 그어지며 나타남 (금색 선)")]
        public bool drawLine;
    }

    [Header("배경")]
    public CanvasGroup background;
    public float backgroundDuration = 4f;
    [Tooltip("배경 그림이 최종적으로 보이는 정도 (0~1)")]
    [Range(0f, 1f)] public float backgroundAlpha = 0.35f;
    [Tooltip("배경이 1.06배에서 1배로 천천히 줄어들며 나타남")]
    public float backgroundZoom = 1.06f;

    [Header("항목 (시간 순)")]
    public Step[] steps = new Step[0];

    [Header("끝")]
    public Button backButton;
    public string titleScene = "Title";

    Vector2[] basePos;
    Coroutine[] running;
    Coroutine bgRunning;
    float endTime;
    bool finished, leaving;

    void Awake()
    {
        basePos = new Vector2[steps.Length];
        running = new Coroutine[steps.Length];
        for (int i = 0; i < steps.Length; i++)
        {
            var s = steps[i];
            basePos[i] = ((RectTransform)s.target.transform).anchoredPosition;
            Apply(i, 0f);
            endTime = Mathf.Max(endTime, s.delay + s.duration);
        }
        if (background != null) ApplyBackground(0f);
        backButton.onClick.AddListener(Back);
    }

    void Start()
    {
        Sound.StopMusic(); // 엔딩 크레딧은 무음 (타이틀로 돌아가면 TitleMenu가 타이틀 음악을 다시 틂)
        if (background != null) bgRunning = StartCoroutine(PlayBackground());
        for (int i = 0; i < steps.Length; i++) running[i] = StartCoroutine(Play(i));
        StartCoroutine(MarkFinished());
    }

    void Update()
    {
        if (leaving) return;
        if (!finished)
        {
            if (AnyPressed()) SkipToEnd();
        }
        else if (ConfirmPressed()) Back();
    }

    IEnumerator Play(int i)
    {
        var s = steps[i];
        yield return Wait(s.delay);
        for (float t = 0f; t < s.duration; t += Time.unscaledDeltaTime)
        {
            Apply(i, t / s.duration);
            yield return null;
        }
        Apply(i, 1f);
    }

    IEnumerator PlayBackground()
    {
        for (float t = 0f; t < backgroundDuration; t += Time.unscaledDeltaTime)
        {
            ApplyBackground(t / backgroundDuration);
            yield return null;
        }
        ApplyBackground(1f);
    }

    IEnumerator MarkFinished()
    {
        yield return Wait(endTime);
        finished = true;
    }

    static IEnumerator Wait(float seconds)
    {
        for (float t = 0f; t < seconds; t += Time.unscaledDeltaTime) yield return null;
    }

    static float EaseOut(float t) => 1f - Mathf.Pow(1f - Mathf.Clamp01(t), 3f);

    void Apply(int i, float t)
    {
        var s = steps[i];
        float e = EaseOut(t);
        var rt = (RectTransform)s.target.transform;
        if (s.drawLine)
        {
            s.target.alpha = t > 0f ? 1f : 0f;
            rt.localScale = new Vector3(e, 1f, 1f);
        }
        else
        {
            s.target.alpha = e;
            rt.anchoredPosition = basePos[i] + new Vector2(0f, -s.rise * (1f - e));
        }
        bool shown = t >= 1f;
        s.target.interactable = shown;   // 다 나타난 뒤에만 누를 수 있음 (돌아가기 버튼)
        s.target.blocksRaycasts = shown;
    }

    void ApplyBackground(float t)
    {
        float e = EaseOut(t);
        background.alpha = backgroundAlpha * e;
        float scale = Mathf.Lerp(backgroundZoom, 1f, e);
        background.transform.localScale = new Vector3(scale, scale, 1f);
    }

    public void SkipToEnd()
    {
        StopAllCoroutines();
        for (int i = 0; i < steps.Length; i++) Apply(i, 1f);
        if (background != null) ApplyBackground(1f);
        finished = true;
    }

    public void Back()
    {
        if (leaving) return;
        leaving = true;
        SceneFader.Load(titleScene);
    }

    static bool AnyPressed()
    {
        if (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame) return true;
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) return true;
        var g = Gamepad.current;
        return g != null && (g.buttonSouth.wasPressedThisFrame || g.buttonEast.wasPressedThisFrame || g.startButton.wasPressedThisFrame);
    }

    static bool ConfirmPressed()
    {
        var k = Keyboard.current;
        if (k != null && (k.escapeKey.wasPressedThisFrame || k.enterKey.wasPressedThisFrame || k.spaceKey.wasPressedThisFrame)) return true;
        var g = Gamepad.current;
        return g != null && (g.buttonSouth.wasPressedThisFrame || g.buttonEast.wasPressedThisFrame || g.startButton.wasPressedThisFrame);
    }
}
