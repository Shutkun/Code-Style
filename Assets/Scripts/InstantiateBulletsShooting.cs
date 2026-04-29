using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class InstantiateBulletsShooting : MonoBehaviour
{
    [SerializeField] private GameObject _prefab;
    [SerializeField] private Transform _objectToShoot;

    [SerializeField] private float _bulletSpeed;
    [SerializeField] private float _timeWaitShooting;

    private Coroutine _coroutine;

    private void OnEnable()
    {
        _coroutine = StartCoroutine(ShootingDelay());
    }

    private void OnDisable()
    {
        StopCoroutine(_coroutine);
    }

    private void Spawn()
    {
        if (_prefab == null || _objectToShoot == null)
        {
            Debug.LogError("Prefab or target object not assigned!");
        }
        else
        {
            Vector3 _vector3direction = (_objectToShoot.position - transform.position).normalized;
            GameObject NewBullet = Instantiate(_prefab, transform.position + _vector3direction, Quaternion.identity);

            if (NewBullet.TryGetComponent(out Rigidbody component))
            {
                component.transform.up = _vector3direction;
                component.linearVelocity = _vector3direction * _bulletSpeed;
            }
            else
            {
                Debug.Log($"NewBullet doesn't have a Rigidbody component");
            }
        }
    }

    private IEnumerator ShootingDelay()
    {
        WaitForSeconds _waitForSeconds = new WaitForSeconds(_timeWaitShooting);

        while (true)
        {
            Spawn();
            yield return _waitForSeconds;
        }
    }
}