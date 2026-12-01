using UnityEngine;
using UnityEngine.UI;

// 화면 크기가 바뀌면(웹에서 작은 화면 → 전체 화면, 창 크기 조절 등) 모든 글자를 새 크기로 다시 그린다.
// 유니티 기본 Text는 화면이 커져도 처음 크기로 만든 글자 그림을 그대로 늘려 써서 흐려 보인다.
// (마우스를 올리면 글자 색이 바뀌면서 다시 그려지기 때문에 그때만 선명해졌던 것)
// 씬에 따로 놓을 필요 없음: 게임이 시작되면 스스로 만들어지고, 씬이 바뀌어도 남아 있다.
public class TextResolutionRefresh : MonoBehaviour
{
    int width, height;
    int framesLeft = -1;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Create()
    {
        var go = new GameObject("TextResolutionRefresh");
        DontDestroyOnLoad(go);
        go.AddComponent<TextResolutionRefresh>();
    }

    void Start()
    {
        width = Screen.width;
        height = Screen.height;
    }

    void LateUpdate()
    {
        if (Screen.width != width || Screen.height != height)
        {
            width = Screen.width;
            height = Screen.height;
            framesLeft = 2; // Canvas Scaler가 새 배율을 적용한 뒤에 다시 그리도록 2프레임 기다림 (크기가 계속 바뀌는 중이면 끝날 때까지 미룸)
        }
        if (framesLeft > 0 && --framesLeft == 0) Refresh();
    }

    static void Refresh()
    {
        foreach (var text in FindObjectsByType<Text>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            text.SetAllDirty();
    }
}
