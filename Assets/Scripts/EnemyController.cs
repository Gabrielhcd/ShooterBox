using StarterAssets;
using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    FirstPersonController firstPersonController;
    NavMeshAgent navMeshAgent;

    const string PLAYER_TAG = "Player";

    void Awake()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
    }

    void Start()
    {
        firstPersonController = FindFirstObjectByType<FirstPersonController>();
    }

    
    void Update()
    {
        if (!firstPersonController) return;
        navMeshAgent.SetDestination(firstPersonController.transform.position);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(PLAYER_TAG))
        {
            Enemy enemy = GetComponent<Enemy>();
            enemy.SelfDestruct();   
        }
    }

}
