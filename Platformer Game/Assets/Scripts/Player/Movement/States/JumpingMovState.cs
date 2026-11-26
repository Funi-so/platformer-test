using UnityEngine;

public class JumpingMovState : MovementState
{
    bool trigger = false;
    bool runningJump = false;
    public JumpingMovState(MovementStateMachine.MovementStates stateKey) : base(stateKey)
    {
        
    }
    public override void EnterState()
    {
        trigger = false;
        if(MovementContext.noor.GetVelocity().magnitude > MovementContext.noor.MaxWalkSpeed){
            runningJump = true;
        }
        else {
            runningJump=false;
        }

        MovementContext.jumpBuffer = false;
        MovementContext.animator.SetBool("Grounded", false);
        MovementContext.animator.SetBool("Running Jump", runningJump);
        MovementContext.animator.SetTrigger("Jump");
        MovementContext.animator.SetFloat("Y Speed", 1);
    }


    public override void ExitState()
    {
    }

    public override MovementStateMachine.MovementStates GetNextState()
    {
        if(trigger == false)
        {
            return StateKey;
        }
        else
        {
            if(!runningJump){
                MovementContext.noor.SetVelocity(MovementContext.noor.transform.forward * MovementContext.noor.MaxWalkSpeed*0.5f
                        + Vector3.up*6);
            }
            else
            {
                MovementContext.noor.SetVelocity(MovementContext.noor.transform.forward * MovementContext.noor.MaxRunSpeed * 1.0f
                        + Vector3.up*6);
            }
            return MovementStateMachine.MovementStates.Airborne;
        }

    }

    public override void UpdateState()
    {
        // drag
        /*MovementContext.noor.SetVelocity(
                    MovementContext.noor.GetVelocity().normalized 
                    * Mathf.Max(0, MovementContext.noor.GetVelocity().magnitude 
                    - MovementContext.noor.GroundStopping * Time.deltaTime)
            );
        */
        MovementContext.noor.transform.Translate(MovementContext.noor.GetVelocity()*0.5f * Time.deltaTime, Space.World);
    }

    public override bool Event(string message)
    {
        if (message == "jump")
        {
            trigger = true;
            return true;
        }
        else
        {
            return false;
        }
    }
}
