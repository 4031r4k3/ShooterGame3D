using System;
using UnityEngine;


public interface IInput
{
    public bool IsShooting { get; }
    public bool IsScoping { get; }
}