using UnityEngine;
using System.Collections.Generic;

public class BulletsPool : MonoBehaviour
{
    [SerializeField] private Bullet _bulletPrefab;
    [SerializeField] private int _poolSize;

    private Queue<Bullet> _pool;

    private void Awake()
    {
        Initialize();
    }

    private void OnDisable()
    {
        foreach (var bullet in _pool)
        {
            bullet.Deactivated -= OnBulletDeactivated;
        }
    }

    public Bullet GetBullet()
    {
        if (_pool.Count > 0)
        {
            return _pool.Dequeue();
        }
        else { return SpawnBullet(); }
    }

    private void Initialize()
    {
        _pool = new Queue<Bullet>();
        for (int i = 0; 1 < _poolSize; i++)
        {
            _pool.Enqueue(SpawnBullet());
        }
    }

    private Bullet SpawnBullet()
    {
        Bullet bullet = Instantiate(_bulletPrefab);
        bullet.Deactivated += OnBulletDeactivated;
        return bullet;
    }

    private void OnBulletDeactivated(Bullet bullet)
    {
        _pool.Enqueue(bullet);
    }
}
