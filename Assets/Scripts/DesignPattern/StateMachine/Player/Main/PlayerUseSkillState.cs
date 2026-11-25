using DesignPattern.StateMachine.Player.Base;
using System;
using System.Collections;
using Attack.SkillFactory;
using UnityEngine;

namespace DesignPattern.StateMachine.Player.Main
{
    public class PlayerUseSkillState : PlayerBaseState
    {
        private ISkill currentSkill;
        private SkillActiveType skill;
        public PlayerUseSkillState(PlayerStateMachine playerStateMachine) : base(playerStateMachine)
        {

        }

        public override void Enter()
        {
            GetTheSkillActive();

            if (!skill.canUse) // if in cooldown
            {
                playerStateMachine.ReturnLocomotion();
                return;
            }

            currentSkill = UseSkill(skill.skillType);

            if (currentSkill is null)
            {
                playerStateMachine.ReturnLocomotion();
                return;
            }
            ResetAfterSkill(currentSkill.SkillEffect);
            playerStateMachine.Animator.CrossFadeInFixedTime(skill.skillAnimationName, .1f, 0);
        }

        public override void Tick(float deltaTime)
        {
            var normalizeTime = GetNormalizeTime(playerStateMachine.Animator, skill.skillAnimationTag, 0);
            if (normalizeTime < .9f) return;
            playerStateMachine.ReturnLocomotion();
            return;
        }

        public override void Exit()
        {

        }

        private ISkill UseSkill(SkillType skillType)
        {
            var skill = SkillFactory.CreateSkill(skillType);

            if (skill == null) return null;

            if (playerStateMachine.Mana.CurrentMana < skill.ManaCost) return null;

            playerStateMachine.SkillActive.CallUseSkillSuccess(playerStateMachine.SkillNumber);

            skill.Cast(playerStateMachine);
            return skill;
        }

        private void ResetAfterSkill(SkillEffect skillEffect)
        {
            switch (skillEffect)
            {
                case SkillEffect.NonEffect:
                case SkillEffect.Inescapable:
                case SkillEffect.Stunned:
                case SkillEffect.ThrowUp:
                    break;
                case SkillEffect.NoDamage:
                    playerStateMachine.StartCoroutine(Count(1f, () =>
                    {
                        playerStateMachine.Health.NoDamage = false;
                        ResetToMainMaterial();
                    }
                    ));
                    break;
                case SkillEffect.Invisible:
                    playerStateMachine.StartCoroutine(Count(5f, () =>
                    {
                        playerStateMachine.Invisible = false;
                        ResetToMainMaterial();
                    }));
                    break;
                case SkillEffect.PullBack:
                case SkillEffect.AttractiveForce:
                case SkillEffect.PushOut:
                default:
                    return;
            }
        }

        private static IEnumerator Count(float time, Action callback)
        {
            yield return new WaitForSecondsRealtime(time);
            callback?.Invoke();
        }

        private void ResetToMainMaterial()
        {
            playerStateMachine.HeadNormal.SetActive(true);
            playerStateMachine.HeadIndestructible.SetActive(false);
            playerStateMachine.HeadInvisible.SetActive(false);

            playerStateMachine.ArmNormal.SetActive(true);
            playerStateMachine.ArmIndestructible.SetActive(false);
            playerStateMachine.ArmInvisible.SetActive(false);


            playerStateMachine.TorsoNormal.SetActive(true);
            playerStateMachine.TorsoIndestructible.SetActive(false);
            playerStateMachine.TorsoInvisible.SetActive(false);


            playerStateMachine.ClothInvisible.SetActive(false);
            playerStateMachine.HairInvisible.SetActive(false);
            playerStateMachine.HarnessInvisible.SetActive(false);
            playerStateMachine.LegInvisible.SetActive(false);
        }

        private void GetTheSkillActive()
        {
            skill = playerStateMachine.SkillNumber switch
            {
                1 => playerStateMachine.SkillActive.changingTheGameSkill,
                2 => playerStateMachine.SkillActive.escapeSkill,
                3 => playerStateMachine.SkillActive.responseSkill,
                _ => null
            };
        }
    }
}