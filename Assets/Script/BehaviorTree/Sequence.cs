using System.Collections.Generic;

public class Sequence : BT_Node
{
    private List<BT_Node> children;
    private int CurrIndex = 0;

    public Sequence (List<BT_Node> children)
    {
        this.children = children;
    }

    public override State Tick()
    {
        while (CurrIndex < children.Count)
        {
            State CurrState = children[CurrIndex].Tick();  //Check Return State

            if (CurrState == State.Running)
            {
                return State.Running;
            }
            if (CurrState == State.Failure)
            {
                CurrIndex = 0;
                return State.Failure;
            }

            // State.Success  next node            
            CurrIndex++;
        }
        CurrIndex = 0;
        return State.Success;
    }
}
