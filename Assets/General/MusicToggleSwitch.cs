using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class MusicToggleSwitch : MonoBehaviour
{
    [Header("Wiring")]
    [SerializeField] private Toggle toggle;
    [SerializeField] private RectTransform knob;
    [SerializeField] private Image track;
    [SerializeField] private AudioSource targetMusicSource;

    [Header("Knob Positions (X)")]
    [SerializeField] private float offX = -15f;
    [SerializeField] private float onX = 15f;

    [Header("Colors")]
    [SerializeField] private Color offColor = new Color(0.72f, 0.72f, 0.72f);
    [SerializeField] private Color onColor = new Color(0.18f, 0.80f, 0.20f);

    [Header("Animation")]
    [SerializeField] private float duration = 0.18f;
    [SerializeField] private AnimationCurve easing = AnimationCurve.EaseInOut(0, 0, 1, 1);

    private Coroutine anim;

    private const string PREF_KEY = "MusicEnabled";

    private void Reset()
    {
        toggle = GetComponent<Toggle>();
        if (track == null) track = GetComponentInChildren<Image>();
    }

    private void Awake()
    {
        if (toggle == null) toggle = GetComponent<Toggle>();
        toggle.onValueChanged.AddListener(OnToggle);
    }

    private void Start()
    {
        bool isOn = PlayerPrefs.GetInt(PREF_KEY, 1) == 1; 
        toggle.SetIsOnWithoutNotify(isOn);
        ApplyAudio(isOn);
        SnapVisual(isOn);
    }

    private void OnDestroy()
    {
        toggle.onValueChanged.RemoveListener(OnToggle);
    }

    private void OnToggle(bool isOn)
    {
        PlayerPrefs.SetInt(PREF_KEY, isOn ? 1 : 0);
        PlayerPrefs.Save();

        ApplyAudio(isOn);

        if (anim != null) StopCoroutine(anim);
        anim = StartCoroutine(Animate(isOn));
    }

    private void ApplyAudio(bool isOn)
    {
        if (targetMusicSource != null)
        {
            targetMusicSource.mute = !isOn;
        }
    }

    private IEnumerator Animate(bool isOn)
    {
        float t = 0f;
        float startX = knob.anchoredPosition.x;
        float endX = isOn ? onX : offX;

        Color startC = track.color;
        Color endC = isOn ? onColor : offColor;

        while (t < 1f)
        {
            t += Time.unscaledDeltaTime / duration;
            float e = easing.Evaluate(Mathf.Clamp01(t));

            float x = Mathf.Lerp(startX, endX, e);
            knob.anchoredPosition = new Vector2(x, knob.anchoredPosition.y);
            track.color = Color.Lerp(startC, endC, e);

            yield return null;
        }

        knob.anchoredPosition = new Vector2(endX, knob.anchoredPosition.y);
        track.color = endC;
        anim = null;
    }

    private void SnapVisual(bool isOn)
    {
        knob.anchoredPosition = new Vector2(isOn ? onX : offX, knob.anchoredPosition.y);
        track.color = isOn ? onColor : offColor;
    }
    public void SyncFromPrefs()
    {
        bool isOn = PlayerPrefs.GetInt("MusicEnabled", 1) == 1;
        toggle.SetIsOnWithoutNotify(isOn);
        ApplyAudio(isOn);
        SnapVisual(isOn);
    }

}