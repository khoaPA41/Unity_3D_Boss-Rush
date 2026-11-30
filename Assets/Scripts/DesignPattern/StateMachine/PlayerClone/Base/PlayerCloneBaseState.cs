using DesignPattern.StateMachine.Base;
using UnityEngine;

namespace DesignPattern.StateMachine.PlayerClone.Base
{
    public abstract class PlayerCloneBaseState : State
    {
        protected readonly PlayerCloneStateMachine cloneStateMachine;

        protected PlayerCloneBaseState(PlayerCloneStateMachine cloneStateMachine)
        {
            this.cloneStateMachine = cloneStateMachine;
        }


        protected void Move(Vector3 motion, float deltaTime)
        {
            cloneStateMachine.CharacterController.Move((motion + cloneStateMachine.ForceReceiver.Movement) * deltaTime);
        }

        protected void Move(float deltaTime)
        {
            Move(Vector3.zero, deltaTime);
        }


        protected Vector3 DirToTarget()
        {
            if (!HasTarget()) return Vector3.zero;
            return (cloneStateMachine.Target.transform.position - cloneStateMachine.transform.position).normalized;
        }

        protected void FaceTarget()
        {
            var dir = DirToTarget();
            if (dir == Vector3.zero) return;
            cloneStateMachine.transform.rotation = Quaternion.LookRotation(dir);
        }

        protected bool IsAttackRange()
        {
            if (!HasTarget()) return false;

            return (cloneStateMachine.Target.transform.position - cloneStateMachine.transform.position).sqrMagnitude <=
                                         cloneStateMachine.AttackRange * cloneStateMachine.AttackRange;
        }

        protected bool HasTarget()
        {
            return cloneStateMachine.Target != null && cloneStateMachine.Target.activeInHierarchy;
        }
    }
}
