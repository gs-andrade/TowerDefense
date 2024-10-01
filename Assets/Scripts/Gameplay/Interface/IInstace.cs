using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IInstace 
{
    void OnTakeDamage(IDamagable damager);
    void ForceTarget(IDamagable target);
    Node GetCurrentNode();
}
