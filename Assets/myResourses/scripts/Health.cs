using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;

public class Health : MonoBehaviour
{
    // поля
    private int minHealth = 0;
    private int maxHealth = 100;
    private int _health = 100;


    //методы
    public void TakeDamage(int damage)
    {
        int healthAfterGettingDamage = _health - damage;
        _health = Mathf.Max(healthAfterGettingDamage, minHealth);
        Debug.Log("Урон получен, сейчас хп: " + _health);
    }
    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            TakeDamage(10);
        }
    }
}
