using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    [SerializeReference] private MonoBehaviour _inputSourse;
    private IInput _input;
    [SerializeField] private BulletsPool _pool;
    [SerializeField] private Transform _shootpoint;

    [Space(10)]
    [Header("Shoot Settings")]
    [SerializeField] private float _frequency;
    [SerializeField] private int _maxAmmoCount;
    [SerializeField] private float _reloadDelay;

    private int _ammo;
    private bool _isReloading;
    private float _lastShootTime;

    private void Awake()
    {
        StartCoroutine(_Reload(0));
    }

    private void Update()
    {
        if (CanShoot())
        {
            Shoot();
        }
    }

    private bool CanShoot() => _input.IsShooting && !_isReloading && Time.time - _lastShootTime > 60 / _frequency;
   
    private void Shoot()
    {
        _pool.GetBullet().Activate(_shootpoint);
        _lastShootTime = Time.time;
        _ammo--;

        if (_ammo == 0 )
        {
            StartCoroutine(_Reload(_reloadDelay));
        }
    }

    private IEnumerator _Reload(float delay)
    {
        _isReloading = true;
        yield return new WaitForSeconds(delay);
        _ammo = _maxAmmoCount;
        _isReloading = false;
    }
}
