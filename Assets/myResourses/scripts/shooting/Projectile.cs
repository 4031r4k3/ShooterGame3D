using UnityEngine;
using UnityEngine.VFX;

public class Projectile : MonoBehaviour
{
    [SerializeField] private GameObject _projectile;
    [SerializeField] private Health _targetHealth;
    [SerializeField] private GameObject _spawnPoint;
    [SerializeField] private int _damage = 50;
    [SerializeField] private float _lifetime = 5f;
    private float _timer;

    public void OnEnable()
    {
        _timer = 0f;
    }

    public void Update()
    {
        _timer += Time.deltaTime;
        if (_timer > _lifetime)
        {
            Deactivate();
        }
    }

    public void Deactivate()
    {
        gameObject.SetActive(false);
    }
    public void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.TryGetComponent<Health>(out Health health))
        {
            health.TakeDamage(_damage);
        }

        _targetHealth.TakeDamage(_damage);
    }
}