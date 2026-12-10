using UnityEngine;

public class AttackController : MonoBehaviour
{
    public Transform targetToAttack;

    public Material idleStateMat;
    public Material attackStateMat;
    public Material followStateMat;


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("enemy") && targetToAttack == null)
        {
            targetToAttack = other.transform;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("enemy") && targetToAttack != null)
        {
            targetToAttack = null;
        }
    }

    public void SetIdleMaterial()
    {
        GetComponent<Renderer>().material = idleStateMat;
    }
    public void SetFollowMaterial()
    {
        GetComponent<Renderer>().material = followStateMat;
    }
    public void SetAttackMaterial()
    {
        GetComponent<Renderer>().material = attackStateMat;
    }

    private void OnDrawGizmos()
    {
        //Follow distance area
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, 10f*0.2f);

        //Attack distance area
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position,  1);

        //Stop attack distance area
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, 1.2f);

    }
}
