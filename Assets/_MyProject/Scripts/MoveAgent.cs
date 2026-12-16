using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class MoveAgent : MonoBehaviour
{
    [SerializeField] private Transform target; // Go to player
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private Animator anim;


    private void Start()
    {
        SetNewDestination();
    }

    private void FixedUpdate()
    {
        anim.SetFloat("speed", agent.velocity.sqrMagnitude);
        SetNewDestination();
        FaceTarget(target.position);
    }

    private void SetNewDestination()
    {
        // Set the character's destination to the player's position
        agent.destination = target.position;
    }

    private void FaceTarget(Vector3 destination) 
    {
        Vector3 lookdir = destination - transform.position;
        lookdir.y = 0;
        Quaternion rotation = Quaternion.LookRotation(lookdir);
        transform.rotation = Quaternion.Slerp(transform.rotation, rotation, 0.5f);
    }
}
