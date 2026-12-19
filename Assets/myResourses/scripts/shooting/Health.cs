using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    // поля
    [SerializeField] private int minHealth = 0;
    [SerializeField] private int _health = 100;


    //методы
    public void TakeDamage(int damage)
    {
        int healthAfterGettingDamage = _health - damage;
        _health = Mathf.Max(healthAfterGettingDamage, minHealth);
        Debug.Log("Урон получен, сейчас хп: " + _health);
    }
}
