using UnityEngine;
using UnityEngine.AI;

public class UniteFollowState : StateMachineBehaviour
{
    AttackController attackController;
    NavMeshAgent agent;



    public float attackingDistance = 1f;

    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        attackController = animator.transform.GetComponent<AttackController>();
        agent = animator.transform.GetComponent<NavMeshAgent>();
        attackController.SetAttackMaterial();
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        //l'unit doit elle transitioner vers l'idle state ?
        if(attackController.targetToAttack == null)
        {
            animator.SetBool("IsFollowing", false);

        }
        else
        {

            //si il y a une autre commande a l'unite de bouger
            if(animator.transform.GetComponent<UnitMouvement>().isComandedtoMove == false)
            {
                //l'unit marche vers la target ?
                agent.SetDestination(attackController.targetToAttack.position);
                animator.transform.LookAt(attackController.targetToAttack);


                ////l'unit doit elle transitioner vers l'attaque state ?

                float distanceFromtarget = Vector3.Distance(attackController.targetToAttack.position, animator.transform.position);

                if (distanceFromtarget < attackingDistance)
                {
                    agent.SetDestination(animator.transform.position);
                    animator.SetBool("IsAttacking", true);//avance vers la target
                }
            }
        }

        }





    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {

       

    }
}
