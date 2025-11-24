using System;
using UnityEngine;

public class Detector : MonoBehaviour
{
    private float _minVolume = 0;
    private float _maxVolume = 1;
    private bool _isActive = false;
    
    public event Action<float, bool> Detected;
    public event Action<float, bool> Cleared;

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<Thief>(out _))
        {
            _isActive = true;
            Detected?.Invoke(_maxVolume, _isActive);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent<Thief>(out _))
        {
            _isActive = false;
            Cleared?.Invoke(_minVolume, _isActive);
        }
    }
}
