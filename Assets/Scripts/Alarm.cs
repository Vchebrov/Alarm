using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class Alarm : MonoBehaviour
{
    [SerializeField] private Detector _detector;
    private AudioSource _audioSource;
    private float _minVolume = 0f;
    private float _volumeMultiplicator = 0.2f;

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
        _audioSource.volume = _minVolume;
    }

    private void OnEnable()
    {
        _detector.Detected += OnManageAlarm;
        _detector.Cleared += OnManageAlarm;
    }

    private void OnDisable()
    {
        _detector.Detected -= OnManageAlarm;
        _detector.Cleared -= OnManageAlarm;
    }

    private void OnManageAlarm(float volume, bool isActive)
    {
        Debug.Log($"Status of alarm {isActive}");
        if (isActive)
        {
            _audioSource.Play();
            _audioSource.loop = true;
            StartCoroutine(AdjustVolume(volume));
        }
        else
        {
            StartCoroutine(AdjustVolume(volume));
        }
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

        if (Mathf.Approximately(_audioSource.volume, _minVolume) && Mathf.Approximately(targetVolume, _minVolume))
        {
            _audioSource.Stop();
            Debug.Log("Alarm cleared");
        }
    }
}