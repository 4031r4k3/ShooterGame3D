using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
//using UnityEngine.Rendering;
using UnityEngine.Pool;

public class Weapon : MonoBehaviour
{
    [SerializeField] private GameObject _projectile;
    [SerializeField] private GameObject _spawnPoint;
    [SerializeField] private float _projectileSpeed = 50f;
    [SerializeField] private int _poolSize = 10;
    private int _defaultCapacity = 15;
    private ObjectPool<Projectile> _pool;

    private void Awake()
    {
        _pool = new ObjectPool<Projectile>(CreateProjectile,
            _projectile => _projectile.gameObject.SetActive(true),
            _projectile => _projectile.gameObject.SetActive(false),
            bullet => Destroy(bullet.gameObject),
            true,
            _defaultCapacity,
            _poolSize
            );
        
    }
    public void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Spawn();
        }
    }

    private GameObject GetProjectile()
    {
        foreach (GameObject obj in _pool)
        {
            if (!obj.activeSelf)
                return obj;
        }
        return CreateProjectile();
    }

    public void Spawn()
    {
        GameObject projectile = GetProjectile();
        Vector3 aim = Camera.main.transform.forward;
        projectile.transform.position = _spawnPoint.transform.position;
        projectile.transform.rotation = Quaternion.LookRotation(aim);
        projectile.SetActive(true);
        if (projectile.TryGetComponent<Rigidbody>(out Rigidbody rb))
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.AddForce(aim * _projectileSpeed, ForceMode.VelocityChange);
        }

    }

    private Projectile CreateProjectile()
    {
        GameObject obj = Instantiate(_projectile, _spawnPoint.transform.position, _spawnPoint.transform.rotation);
        obj.Release(true);
        return Projectile;
    }



    //[SerializeField] private Bullet _bulletPrefab;
    //[SerializeField] private int _defaultCapacity = 20;
    //[SerializeField] private int _maxSize = 100;

    //private ObjectPool<Bullet> _pool;


    //}

}
