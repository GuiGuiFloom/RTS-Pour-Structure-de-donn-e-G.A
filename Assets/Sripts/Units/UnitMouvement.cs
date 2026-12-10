using UnityEngine;
using UnityEngine.AI;

public class UnitMouvement : MonoBehaviour
{
    Camera cam;
    NavMeshAgent agent;
    public LayerMask ground;


    private void Start()
    {
        cam = Camera.main;
        agent = GetComponent<NavMeshAgent>();
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(1))
        {
            //Creer un raycast partant de la camera vers le sol
            //si le player appuie sur clique droit
            RaycastHit hit;
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);


            //Si le raycast a touché le ground l'unité se deplacera vers le hit point
            if (Physics.Raycast(ray, out hit, Mathf.Infinity, ground))
            {
                agent.SetDestination(hit.point);

            }

        }


    }
}
