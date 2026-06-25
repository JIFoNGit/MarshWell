using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Horn_Attack : MonoBehaviour
{

    private Horn Horn_;
    private void Start()
    {
        Horn_ = GetComponentInParent<Horn>();
    }

    private void OnTriggerEnter2D(Collider2D Hit)
    {
        if (Hit.CompareTag("Player"))
        {
            if (Hit != null && Hit.TryGetComponent<IDamageable>(out var DmgObj) && Horn_.get_Speed() > 2 && !Horn_.Horn_Attacked)
            {
                DmgObj.TakeDamage(Horn_.getATK_Power(), transform, Horn_.getKnock_Back_Force());
                Horn_.Horn_Attacked = true;
            }
        }

    }
}
