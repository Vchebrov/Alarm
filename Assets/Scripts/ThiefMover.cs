using UnityEngine;

public class ThiefMover : MonoBehaviour
{
   [SerializeField] private Transform[] _wayPoints;
   [SerializeField] private float _speed = 2f;
   private int _index = 0;
   private Transform _currentPoint;
   
   private void Awake()
   {
      if (_wayPoints.Length == 0)
         return;

      if (_index < 0 || _index >= _wayPoints.Length)
      {
         _index = 0;
         return;
      }

      _currentPoint = _wayPoints[_index];
   }
   
   private void Update()
   {
      _currentPoint = _wayPoints[_index];

      transform.position = Vector3.MoveTowards(
         transform.position,
         _currentPoint.position,
         _speed * Time.deltaTime
      );

      if (transform.position == _currentPoint.position)
      {
         SelectNextPoint();
      }
   }

   private void SelectNextPoint()
   {
      _index = ++_index % _wayPoints.Length;
   }
}
