using System.Collections;
using UnityEngine;

public class SpawnerBullets : MonoBehaviour
{
    [SerializeField] private Prefab _prefab;
    [SerializeField] private Transform _target;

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
        if (_prefab == null || _target == null)
        {
            Debug.Log("Prefab or target object not assigned!");
        }
        else
        {
            Vector3 direction = (_target.position - transform.position).normalized;
            Prefab newBullet = Instantiate(_prefab, transform.position + direction, Quaternion.identity);

            if (newBullet.TryGetComponent(out Rigidbody component))
            {
                component.transform.up = direction;
                component.linearVelocity = direction * _bulletSpeed;
            }
            else
            {
                Debug.Log("NewBullet doesn't have a Rigidbody component");
            }
        }
    }

    private IEnumerator ShootingDelay()
    {
        WaitForSeconds waitForSeconds = new WaitForSeconds(_timeWaitShooting);

        while (true)
        {
            Spawn();
            yield return waitForSeconds;
        }
    }
}