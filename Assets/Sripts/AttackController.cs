using UnityEngine;

public class AttackController : MonoBehaviour
{
    public Transform targetToAttack;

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
}
