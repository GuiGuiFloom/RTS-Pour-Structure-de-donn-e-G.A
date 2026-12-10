using UnityEngine;

public class UniteIdleState : StateMachineBehaviour
{

    AttackController attackController;

    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateinfo, int layerindex)
    {
        attackController = animator.transform.GetComponent<AttackController>();
        attackController.SetIdleMaterial();
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {

        if (attackController.targetToAttack != null)
        {

            //switch vers l'etat de follow si l'ennemi a une target a attaquer
            animator.SetBool("IsFollowing", true);
        }
    }
}
