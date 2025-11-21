using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class Alarm : MonoBehaviour
{
    private AudioSource _audioSource;
    private int _targetLayer;
    private string _layerName = "Thief";
    private float _minVolume = 0f;
    private float _maxVolume = 1f;
    private float _volumeMultiplicator = 0.2f;

    private bool _isInside = false;

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
        _targetLayer = LayerMask.NameToLayer(_layerName);
        _audioSource.volume = _minVolume;
    }

    private void Update()
    {
        if (_isInside)
        {
            _audioSource.volume = Mathf.MoveTowards(_audioSource.volume, _maxVolume, _volumeMultiplicator * Time.deltaTime);
        }
        else
        {
            _audioSource.volume = Mathf.MoveTowards(_audioSource.volume, _minVolume, _volumeMultiplicator * Time.deltaTime);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == _targetLayer)
        {
            Debug.Log($"Alarm triggered! {other.gameObject.name} inside!");
            _audioSource.Play();
            _audioSource.loop = true;
            _audioSource.volume = _minVolume;
            _isInside = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        _isInside = false;

        if (_audioSource.volume == _minVolume)
        {
            _audioSource.Stop();
        }
    }
}