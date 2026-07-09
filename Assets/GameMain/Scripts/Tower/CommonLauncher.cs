using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Flower.Data;
using UnityEditor.Animations;
using Random = UnityEngine.Random;

namespace Flower
{
    public class CommonLauncher : Launcher
    {
        public ParticleSystem fireParticleSystem;
        public Animator animator;

        public override void Launch(EntityTargetable target, AttackerData attackerData, ProjectileData projectileData, Vector3 origin, Transform firingPoint)
        {
            GameEntry.Event.Fire(this, ShowEntityInLevelEventArgs.Create(
                attackerData.ProjectileEntityId,
                TypeUtility.GetEntityType(attackerData.ProjectileType),
                null,
                EntityDataProjectile.Create(target, projectileData, origin, firingPoint, firingPoint.position, firingPoint.rotation)));

            PlayParticles(fireParticleSystem, firingPoint.position, target.transform.position);
            if (animator)
            {
                int ran = Random.Range(0, 10) % 2 + 1;
                animator.Play("Attack0" + ran);
            }
        }
    }

}
