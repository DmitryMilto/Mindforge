using UnityEngine;
using UnityEngine.UI;

public class AudioPlayer : MonoBehaviour
{
    [SerializeField] private AudioKeys.SoundClip _clip;
    [SerializeField] private float _volume = 1f;
    [SerializeField] private float _pitch = 1f;

    private Button _button;
    private Toggle _toggle;

    private void Start()
    {
        _button = GetComponent<Button>();
        if (_button != null)
        {
            _button.onClick.AddListener(Play);
            return;
        }

        _toggle = GetComponent<Toggle>();
        if (_toggle != null)
        {
            _toggle.onValueChanged.AddListener(Play);
        }
    }

    private void OnDestroy()
    {
        if (_button != null)
        {
            _button.onClick.RemoveListener(Play);
            return;
        }

        if (_toggle != null)
        {
            _toggle.onValueChanged.RemoveListener(Play);
        }
    }

    public void Play()
    {
       AudioManager<AudioKeys.SoundClip>.Play(_clip, _volume, _pitch);
    }

    private void Play(bool active)
    {
        Play();
    }
}