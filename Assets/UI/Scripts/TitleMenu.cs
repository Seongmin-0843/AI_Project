using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 타이틀 화면 메뉴: 새 게임 / 이어하기 / 설정 / 게임 종료.
public class TitleMenu : MonoBehaviour
{
    [Tooltip("새 게임을 누르면 불러올 씬 (File > Build Profiles의 씬 목록에 있어야 함)")]
    public string newGameScene = "Desk";
    [Tooltip("이어하기를 누르면 불러올 씬")]
    public string continueScene = "Desk";
    [Tooltip("이 키가 PlayerPrefs에 있으면 저장이 있는 것으로 보고 이어하기를 켠다.\n" +
             "저장할 때 PlayerPrefs.SetString(saveKey + \"_Info\", \"챕터 2 · 11/30 14:20\")처럼 안내 문구도 넣어 두면 메뉴 옆에 보인다.")]
    public string saveKey = "NUMB_Save";

    public Button newGameButton, continueButton, settingsButton, quitButton;
    public Text continueInfo;
    [Tooltip("설정 화면이 열려 있는 동안 타이틀 메뉴를 막기 위한 그룹")]
    public CanvasGroup menuGroup;
    public SettingsMenu settings;

    void Awake()
    {
        newGameButton.onClick.AddListener(NewGame);
        continueButton.onClick.AddListener(Continue);
        settingsButton.onClick.AddListener(OpenSettings);
        quitButton.onClick.AddListener(Quit);
        Sound.ClickOn(newGameButton, continueButton, settingsButton, quitButton);
    }

    void Start()
    {
        Sound.Music("TITLE_BGM");
        bool hasSave = PlayerPrefs.HasKey(saveKey);
        continueButton.interactable = hasSave;
        if (continueInfo != null)
            continueInfo.text = hasSave ? PlayerPrefs.GetString(saveKey + "_Info", "") : "저장된 기록 없음";
    }

    void Update()
    {
        if (!menuGroup.interactable) return;
        // 아무것도 선택되지 않은 상태에서 방향키·패드를 누르면 첫 메뉴부터 선택 (마우스만 쓸 때는 강조가 남지 않음)
        var es = EventSystem.current;
        if (es != null && es.currentSelectedGameObject == null && NavigatePressed())
            es.SetSelectedGameObject(newGameButton.gameObject);
    }

    static bool NavigatePressed()
    {
        var k = Keyboard.current;
        if (k != null && (k.upArrowKey.wasPressedThisFrame || k.downArrowKey.wasPressedThisFrame ||
                          k.wKey.wasPressedThisFrame || k.sKey.wasPressedThisFrame))
            return true;
        var g = Gamepad.current;
        return g != null && (g.dpad.up.wasPressedThisFrame || g.dpad.down.wasPressedThisFrame ||
                             g.leftStick.up.wasPressedThisFrame || g.leftStick.down.wasPressedThisFrame);
    }

    public void NewGame() => SceneFader.Load(newGameScene);

    public void Continue() => SceneFader.Load(continueScene);

    public void OpenSettings()
    {
        menuGroup.interactable = false;
        EventSystem.current?.SetSelectedGameObject(null);
        settings.Open(() => menuGroup.interactable = true);
    }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
