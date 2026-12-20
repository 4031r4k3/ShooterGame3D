using System;
using UnityEngine;

[Serializable]
public class DecstopInput : IInput
{
    public bool IsShooting => Input.GetKey(KeyCode.Mouse0);
    public bool IsScoping => Input.GetKey(KeyCode.Mouse1);
}
