using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 씬 넘어갈 때 검은 화면으로 어두워졌다가(페이드 아웃) 새 씬에서 다시 밝아진다(페이드 인).
// 사용: SceneFader.Load("Desk");  씬에 따로 놓을 필요 없음 (스스로 만들어지고, 끝나면 사라짐)
//       SceneFader.Load("Credits", 1.5f);  새 씬에서 밝아지는 시간만 1.5배 (어두워지는 시간은 그대로)
public class SceneFader : MonoBehaviour
{
    const float Duration = 0.6f; // 어두워지는 시간 = 밝아지는 시간 (초). 밝아지는 시간은 Load에서 배율을 줄 수 있음
    static bool busy;

    public static void Load(string scene, float fadeInScale = 1f)
    {
        if (busy) return; // 페이드 도중 또 눌러도 무시
        busy = true;
        var go = new GameObject("SceneFader");
        DontDestroyOnLoad(go);
        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = short.MaxValue - 1; // 모든 UI 위, 밝기 막(BrightnessOverlay) 아래
        go.AddComponent<GraphicRaycaster>();
        var img = new GameObject("Black", typeof(RectTransform)).AddComponent<Image>();
        img.transform.SetParent(go.transform, false);
        img.rectTransform.anchorMin = Vector2.zero;
        img.rectTransform.anchorMax = Vector2.one;
        img.rectTransform.sizeDelta = Vector2.zero;
        img.color = new Color(0f, 0f, 0f, 0f); // 클릭을 막아 페이드 도중 메뉴가 눌리지 않게
        go.AddComponent<SceneFader>().StartCoroutine(Run(img, scene, fadeInScale));
    }

    static IEnumerator Run(Image img, string scene, float fadeInScale)
    {
        yield return Fade(img, 0f, 1f, Duration);
        yield return SceneManager.LoadSceneAsync(scene);
        Time.timeScale = 1f; // 일시 정지 메뉴에서 떠났으면 멈춘 시간을 되돌림
        yield return null; // 새 씬의 첫 화면이 그려진 뒤 밝아지게
        yield return Fade(img, 1f, 0f, Duration * fadeInScale);
        busy = false;
        Destroy(img.canvas.gameObject);
    }

    static IEnumerator Fade(Image img, float from, float to, float time)
    {
        for (float t = 0f; t < time; t += Mathf.Min(Time.unscaledDeltaTime, 1f / 30f))
        {
            img.color = new Color(0f, 0f, 0f, Mathf.Lerp(from, to, t / time));
            Sound.Fade = 1f - img.color.a; // 화면이 어두워지는 만큼 배경 음악도 작게
            yield return null;
        }
        img.color = new Color(0f, 0f, 0f, to);
        Sound.Fade = 1f - to;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatic() => busy = false; // 도메인 리로드를 끈 에디터에서 이전 플레이 값이 남지 않게
}
