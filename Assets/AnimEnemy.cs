using UnityEngine;
using UnityEngine.Timeline;
using UnityEngine.AI;

public class AnimEnemy : MonoBehaviour
{
    Animator animator;
    NavMeshAgent navMeshAgent;

    void Start()
    {
        animator = GetComponent<Animator>();
        navMeshAgent = GetComponent<NavMeshAgent>();
    }

    void OnCollisionEnter(Collision other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
            animator.SetTrigger("Attack");
        }
    }
}
