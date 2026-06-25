
using UnityEngine;

public class LitBg_event : MonoBehaviour
{
    private Little_Bug lt;
    private void Start()
    {
        lt = GetComponentInParent<Little_Bug>();
    }

    public void AttackHit()
    {
        lt.AttackHit();
        //Debug.Log("atk HIt");
    }

    public void AttackEnd()
    {
        lt.AttackEnd();
        //Debug.Log("atk complete");
    }
}
