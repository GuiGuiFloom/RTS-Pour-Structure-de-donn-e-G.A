using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class UniteAttackState : StateMachineBehaviour
{

    NavMeshAgent agent;
    AttackController attackController;

    public float stopAttackDistance = 1.2f;

    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        agent = animator.GetComponent<NavMeshAgent>();
        attackController = animator.GetComponent<AttackController>();
        attackController.SetAttackMaterial();


    }

    public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (attackController.targetToAttack != null && animator.transform.GetComponent<UnitMouvement>().isComandedtoMove == false)
        {
            LookAtTarget();
            //marche vers l'ennemi
            agent.SetDestination(attackController.targetToAttack.position);


            //l'unité doit elle continuer d'attaquer
            float distanceFromtarget = Vector3.Distance(attackController.targetToAttack.position, animator.transform.position);

            if (distanceFromtarget > stopAttackDistance || attackController.targetToAttack == null)
            {
                animator.SetBool("IsAttacking", false);// aller en follow state

                Debug.Log("attacking");
            }

        }
    }

    //methode qui permet a l'unit de rotate son z vers la cible
    private void LookAtTarget()
    {
       Vector3 direction = attackController.targetToAttack.position - agent.transform.position;
        agent.transform.rotation = Quaternion.LookRotation(direction);

        var yRotation = agent.transform.eulerAngles.y;
        agent.transform.rotation = Quaternion.Euler(0, yRotation, 0);

    }

    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        
    }
}
