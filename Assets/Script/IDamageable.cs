using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IDamageable 
{

    void TakeDamage(float dmg, Transform Atker, float Knock_Back_Force);

    float getCurrentHP();

    void Dead();



}
