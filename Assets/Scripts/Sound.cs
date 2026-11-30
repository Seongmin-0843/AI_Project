using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// 소리 재생. 씬에 따로 놓을 필요 없음 (처음 부를 때 스스로 만들어지고 씬이 바뀌어도 남음).
// 소리 파일은 Assets/Resources/Sounds에 둔다. 전체 볼륨은 설정 화면의 볼륨(AudioListener.volume)을 따른다.
//   Sound.Music("GAME_BGM")  배경 음악 바꾸기 (같은 곡이면 그대로)
//   Sound.StopMusic()        배경 음악 끄기
//   Sound.Play("UI_Click")   효과음 한 번
//   Sound.ClickOn(button…)   버튼을 누를 때 UI_Click
public class Sound : MonoBehaviour
{
    const float MusicVolume = 0.5f; // 배경 음악은 효과음보다 작게

    static Sound inst;
    static readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
    AudioSource music, sfx;

    static Sound Inst
    {
        get
        {
            if (inst != null) return inst;
            var go = new GameObject("Sound");
            DontDestroyOnLoad(go);
            // 타이틀·책상 씬 카메라에 소리를 듣는 AudioListener가 없어서 여기 하나 둔다 (씬에 이미 있으면 그걸 씀)
            if (FindFirstObjectByType<AudioListener>() == null) go.AddComponent<AudioListener>();
            inst = go.AddComponent<Sound>();
            inst.music = go.AddComponent<AudioSource>();
            inst.music.loop = true;
            inst.music.playOnAwake = false;
            inst.music.volume = MusicVolume;
            inst.sfx = go.AddComponent<AudioSource>();
            inst.sfx.playOnAwake = false;
            return inst;
        }
    }

    static AudioClip Clip(string name)
    {
        if (!clips.TryGetValue(name, out var c))
        {
            c = Resources.Load<AudioClip>("Sounds/" + name);
            if (c == null) Debug.LogError($"소리 파일이 없음: Resources/Sounds/{name}");
            clips[name] = c;
        }
        return c;
    }

    public static void Music(string name)
    {
        var s = Inst;
        var c = Clip(name);
        if (c == null || (s.music.clip == c && s.music.isPlaying)) return;
        s.music.clip = c;
        s.music.Play();
    }

    // 배경 음악 끄기 (엔딩 크레딧은 무음). 다음 Music 호출 때 다시 틀어짐
    public static void StopMusic() => Inst.music.Stop();

    public static void Play(string name, float volume = 1f)
    {
        var c = Clip(name);
        if (c != null) Inst.sfx.PlayOneShot(c, volume);
    }

    public static void ClickOn(params Button[] buttons)
    {
        foreach (var b in buttons)
            if (b != null) b.onClick.AddListener(() => Play("UI_Click"));
    }

    // 씬 전환 페이드(SceneFader)와 함께 배경 음악도 줄였다 키운다 (0 = 무음, 1 = 원래 크기)
    public static float Fade
    {
        set => Inst.music.volume = MusicVolume * Mathf.Clamp01(value);
    }
}
