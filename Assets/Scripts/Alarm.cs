using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class Alarm : MonoBehaviour
{
    private AudioSource _audioSource;
    private float _minVolume = 0f;
    private float _maxVolume = 1f;
    private float _volumeMultiplicator = 0.2f;

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
        _audioSource.volume = _minVolume;
        _audioSource.loop = true;
    }

    public void IncreaseVolume()
    {
        _audioSource.Play();
        StartCoroutine(AdjustVolume(_maxVolume));
    }

    public void DecreaseVolume()
    {
        StartCoroutine(AdjustVolume(_minVolume));
    }

    private IEnumerator AdjustVolume(float targetVolume)
    {
        Debug.Log("Adjusting volume to: " + targetVolume);
        while (_audioSource.volume != targetVolume)
        {
            _audioSource.volume =
                Mathf.MoveTowards(_audioSource.volume, targetVolume, _volumeMultiplicator * Time.deltaTime);

            yield return null;
        }

        if (targetVolume == _minVolume)
        {
            _audioSource.Stop();
            Debug.Log("Alarm cleared");
        }
    }
}