using UnityEngine;

public class WaitNode : BT_Node
{
    private float Timer;
    private float WaitT;

    public WaitNode(float Ti) 
    {
        WaitT = Ti;
        Timer = 0;
    }

    public override State Tick()
    {
        Timer += Time.deltaTime;
        

        if (Timer < WaitT)
        {
            return State.Running;
        }


        Timer = 0;
        return State.Success;
    }

}
    

