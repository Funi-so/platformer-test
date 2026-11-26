using UnityEngine;

public class TouchEnvState: EnvironmentInteractionState
{
    public float _elapsedTime = 0f;
    public float _resetThreshold = 0.5f;
    public TouchEnvState(EnvironmentInteractionContext context, EnvironmentInteractionStateMachine.EEnvironmentInteractionState estate) : base(context, estate)
    {
        EnvironmentInteractionContext Context = context;
    }
    public override void EnterState()
    {
        Debug.Log("Entrou no Estado Touch");
        _elapsedTime = 0f;
    }
    public override void ExitState(){}
    public override void UpdateState()
    {
        _elapsedTime += Time.deltaTime;
    }
    public override EnvironmentInteractionStateMachine.EEnvironmentInteractionState GetNextState()
    {
        if(_elapsedTime > _resetThreshold || CheckShouldReset())
        {
            return EnvironmentInteractionStateMachine.EEnvironmentInteractionState.Reset;
        }
        return StateKey;
    }
    public override void OnTriggerEnter(Collider other){ StartIKTargetPositionTracking(other);}
    public override void OnTriggerStay(Collider other){ UpdateIKTargetPosition(other);}
    public override void OnTriggerExit(Collider other){ResetIKTargetPositionTracking(other);}

    public override bool Event(string message)
    {
        throw new System.NotImplementedException();
    }
}
