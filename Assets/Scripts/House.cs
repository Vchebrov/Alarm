using UnityEngine;

public class House : MonoBehaviour
{
    [SerializeField] private Detector _detector;
    [SerializeField] private Alarm _alarm;
    
    private void OnEnable()
    {
        _detector.Detected += OnActivated;
        _detector.Cleared += OnCleared;
    }
    
    private void OnDisable()
    {
        _detector.Detected -= OnActivated;
        _detector.Cleared -= OnCleared;
    }
    
    private void OnActivated(bool isActive)
    {
        if (isActive)
        {
            _alarm.IncreaseVolume();
        }
    }
    
    private void OnCleared(bool isActive)
    {
        if (!isActive)
        {
            _alarm.DecreaseVolume();
        }
    }
}
