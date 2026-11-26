using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;

public class GroundedMovState : MovementState
{
    public GroundedMovState(MovementStateMachine.MovementStates stateKey) : base(stateKey)
    {
        
    }

    public override void EnterState()
    {
        //Debug.Log("enter grounded");
        MovementContext.animator.SetFloat("Y Speed", 0);

        RaycastHit hit;

        // mid down raycast
        Ray ray = new Ray(MovementContext.noor.transform.position + Vector3.up,Vector3.down);
        if(Physics.Raycast(ray, out hit, 1.2f, MovementContext.noor.GetCollisionLayers()))
        {
            // update ground normal
            MovementContext.groundNormal = hit.normal;
            // ground is sticky
            MovementContext.noor.transform.position = new Vector3(MovementContext.noor.transform.position.x,
                    Mathf.Max(hit.point.y,MovementContext.noor.transform.position.y),
                    MovementContext.noor.transform.position.z);
            
            MovementContext.noor.SetVelocity(Vector3.ProjectOnPlane(MovementContext.noor.GetVelocity(),hit.normal));
        }

        // TODO "soft landing" logic
    }

    public override bool Event(string message)
    {
        throw new System.NotImplementedException();
    }

    public override void ExitState()
    {
        //Debug.Log("exit grounded");
    }

    public override MovementStateMachine.MovementStates GetNextState()
    {
        RaycastHit hit;

        if(MovementContext.noor.GetVelocity().magnitude >= MovementContext.noor.MaxWalkSpeed)
        {
            return MovementStateMachine.MovementStates.Running;
        }

        if (MovementContext.jumpBuffer)
        {
            return MovementStateMachine.MovementStates.Jumping;
        }
        
        // mid down raycast
        Ray ray = new Ray(MovementContext.noor.transform.position + Vector3.up,Vector3.down);
        if(Physics.Raycast(ray, out hit, 1.2f, MovementContext.noor.GetCollisionLayers()))
        {
            // update ground normal
            MovementContext.groundNormal = hit.normal;
            // ground is sticky
            MovementContext.noor.transform.position = new Vector3(MovementContext.noor.transform.position.x,
                    Mathf.Min(hit.point.y,MovementContext.noor.transform.position.y),
                    MovementContext.noor.transform.position.z);
            
            // TODO "slide off" logic
        }
        else
        {
            // didn't find ground
            return MovementStateMachine.MovementStates.Airborne;
        }
        return StateKey;
    }


    public override void UpdateState()
    {
        // stopping/drag
        if(MovementContext.inputVector.sqrMagnitude <= 0.001)
        {
            MovementContext.noor.SetVelocity(
                    MovementContext.noor.GetVelocity().normalized 
                    * Mathf.Max(0, MovementContext.noor.GetVelocity().magnitude 
                    - MovementContext.noor.GroundStopping * Time.deltaTime)
            );
        }

        Vector3 forward = MovementContext.camera.transform.forward;
        forward.y = 0;
        forward = forward.normalized;
        Vector3 currVel = MovementContext.noor.GetVelocity();
        //Debug.Log("input " + MovementContext.inputVector);

        Vector3 worldInput = (MovementContext.camera.transform.right * MovementContext.inputVector.x) +
                (forward * MovementContext.inputVector.y);
        
        worldInput = Quaternion.FromToRotation(Vector3.up, MovementContext.groundNormal) * worldInput;

        MovementContext.noor.SetVelocity(
                currVel + (worldInput * MovementContext.noor.GroundAcceleration * Time.deltaTime)
        );

        MovementContext.animator.SetBool("Grounded", true);
        MovementContext.animator.SetFloat("Speed", Mathf.Clamp(MovementContext.noor.GetVelocity().magnitude /5,-1,1));
        //Debug.Log("worldinput " + worldInput);
        //Debug.Log("velocity " + MovementContext.noor.GetVelocity());
        //Debug.Log("delta " + Time.deltaTime);

        // walls
        Vector3 midNoor = MovementContext.noor.transform.position + Vector3.up * 0.9f;
        Collider[] walls = Physics.OverlapSphere(midNoor,0.75f, MovementContext.noor.GetCollisionLayers());
        Vector3 normal;

        if(walls.Length > 0)
        {
            // get closest wall
            Vector3 closestPoint = Vector3.positiveInfinity;
            foreach(Collider wall in walls)
            {
                Vector3 point = Physics.ClosestPoint(midNoor, wall, wall.transform.position, wall.transform.rotation);
                normal = midNoor - point;
                float distance = normal.sqrMagnitude;
                if(distance <= 0.4f && Vector3.Dot(MovementContext.noor.GetVelocity(), normal) <= 0)
                {
                    MovementContext.noor.SetVelocity(MovementContext.noor.GetVelocity().ProjectOntoPlane(normal));
                    MovementContext.noor.transform.position += (normal.normalized * 0.4f) - normal;
                }

                if(distance < (closestPoint - midNoor).sqrMagnitude)
                {
                    closestPoint = point;
                }
            }
            normal = midNoor - closestPoint;
            Debug.DrawRay(closestPoint, normal, Color.darkOrange);
            
            // react to wall
            
            MovementContext.noor.SetVelocity(MovementContext.noor.GetVelocity().ProjectOntoPlane(Vector3.up));
        }

        if(MovementContext.noor.GetVelocity().magnitude <= 0.001) return;

        // translation
        MovementContext.noor.transform.Translate(MovementContext.noor.GetVelocity() * Time.deltaTime, Space.World);

        // rotation
        MovementContext.noor.transform.rotation = Quaternion.RotateTowards(
                MovementContext.noor.transform.rotation,
                Quaternion.LookRotation(Vector3.ProjectOnPlane(currVel,Vector3.up),Vector3.up),
                MovementContext.noor.RotationSpeed * Time.deltaTime
        );
    }
}
