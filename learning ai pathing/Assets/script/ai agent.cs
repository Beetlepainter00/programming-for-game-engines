using UnityEngine;
using UnityEngine.AI;


public class aiagent : MonoBehaviour
{


    [SerializeField]
    private agenttarget target = null;
    private NavMeshAgent agent = null;
    private Vector3 prevTarget = Vector3.zero;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    // Update is called once per frame
    void Update()
    {
        if ((prevTarget - target.transform.position).sqrMagnitude > 0.0f)
        {
            agent.SetDestination(target.transform.position);
            prevTarget = target.transform.position;
        }
    }
}
