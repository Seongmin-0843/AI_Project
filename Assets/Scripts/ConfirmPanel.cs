using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// 엔딩: 채무 상환 완료 확인서. 서명란에 마우스로 서명 → [제출] → "접수되었습니다" → done
public class ConfirmPanel : MonoBehaviour
{
    public GameObject panel;
    public SignaturePad pad;
    public Button submit;
    [Tooltip("서명 없이 [제출]을 눌렀을 때 나오는 안내")]
    public Text hint;
    [Tooltip("제출 뒤 나오는 접수 안내 (띠 + 글자)")]
    public GameObject received;
    public Text dayValue;
    [Tooltip("접수 안내를 보여 주는 시간 (초)")]
    public float receivedTime = 2.5f;

    Action onDone;

    public bool IsOpen => panel.activeSelf;

    void Awake()
    {
        submit.onClick.AddListener(Submit);
        pad.Started = () => hint.gameObject.SetActive(false);
        panel.SetActive(false);
    }

    public void Show(int day, Action done)
    {
        onDone = done;
        // 상환 완료일 = 플레이하는 실제 오늘 날짜 (day는 쓰지 않음)
        var today = DateTime.Today;
        if (dayValue != null) dayValue.text = $"{today.Year}년 {today.Month}월 {today.Day}일";
        hint.gameObject.SetActive(false);
        received.SetActive(false);
        submit.interactable = true;
        pad.enabled = true;
        pad.Clear();
        panel.SetActive(true);
    }

    void Submit()
    {
        if (!pad.HasInk) { hint.gameObject.SetActive(true); return; }
        submit.interactable = false;
        pad.enabled = false; // 제출한 뒤에는 더 못 그림
        hint.gameObject.SetActive(false);
        received.SetActive(true);
        StartCoroutine(Finish());
    }

    IEnumerator Finish()
    {
        yield return new WaitForSecondsRealtime(receivedTime);
        onDone?.Invoke();
    }
}
