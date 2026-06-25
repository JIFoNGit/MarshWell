
public class AttackNode : BT_Node
{
    private Enemy_Base Enemy;
    private bool started = false;

    public AttackNode (Enemy_Base ene)
    {
        
        this.Enemy = ene;

    }



    public override State Tick()
    {
        if (!started) //Attack animation start
        {
            Enemy.AttackNew();
            started = true;
        }

        if (Enemy.IsAttacking)  //Attacking
        {
            return State.Running;
        }
               

        //animation end
        started = false;
        return State.Success;


    }

    //Using animation-controlled timing
}

