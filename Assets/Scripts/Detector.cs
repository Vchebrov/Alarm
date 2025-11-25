using System;
using UnityEngine;

public class Detector : MonoBehaviour
{
    private float _minVolume = 0;
    private float _maxVolume = 1;
    private bool _isActive = false;
    
    public event Action<bool> Detected;
    public event Action<bool> Cleared;

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<Thief>(out _))
        {
            _isActive = true;
            Detected?.Invoke(_isActive);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent<Thief>(out _))
        {
            _isActive = false;
            Cleared?.Invoke(_isActive);
        }
    }
}
