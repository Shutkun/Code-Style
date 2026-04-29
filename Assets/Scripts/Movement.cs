using UnityEngine;

public class Movement : MonoBehaviour
{
    [SerializeField] private float _speed;

    private Transform _allPlacesPoint;
    private Transform[] _pointPlaces;
    private int _numberOfPlace;

    private void Start()
    {
        FillPointPlacess();
    }

    private void Update()
    {
        Move();
    }

    private void Move()
    {
        Transform _pointByNumber = _pointPlaces[_numberOfPlace];
        transform.position = Vector3.MoveTowards(transform.position, _pointByNumber.position, _speed * Time.deltaTime);

        if (transform.position == _pointByNumber.position)
        {
            NextPlaceTaker();
        }
    }

    private void FillPointPlacess()
    {
        _pointPlaces = new Transform[_allPlacesPoint.childCount];

        for (int i = 0; i < _allPlacesPoint.childCount; i++)
        {
            Transform child = _allPlacesPoint.GetChild(i);

            if (child != null)
            {
                _pointPlaces[i] = child;
            }
            else
            {
                Debug.Log($"Child index {i} - null");
            }
        }
    }

    private Vector3 NextPlaceTaker()
    {
        _numberOfPlace++;

        if (_numberOfPlace == _pointPlaces.Length)
        {
            _numberOfPlace = 0;
        }

        Vector3 thisPointVector = _pointPlaces[_numberOfPlace].transform.position;
        transform.forward = thisPointVector - transform.position;

        return thisPointVector;
    }
}