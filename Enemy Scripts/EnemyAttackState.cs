using UnityEngine;

public class EnemyAttackState : EnemyBaseState
{
    public override void EnterState(EnemyStateManager enemy)
    {
        enemy.EnemyLeftHand.enabled = true;
        enemy.EnemyRightHand.enabled = true;

        enemy.Agent.isStopped = true;
    }
    public override void UpdateState(EnemyStateManager enemy)
    {
        var playerLocation = enemy.PlayerLocation.position;
        var enemyProximity = Vector3.Distance(enemy.transform.position, playerLocation);

        if (enemyProximity < enemy.EnemyConfig.AttackDistance)
        {
            enemy.EnemyAnimator.SetBool("IsAttacking", true);
        }
        else
        {
            enemy.EnemyAnimator.SetBool("IsAttacking", false);
            enemy.SwitchState(enemy.ChaseState);
        }
    }
    public override void OnCollisionEnter(EnemyStateManager enemy, Collision collision)
    {
        if (collision.gameObject.layer == 9)
        {
            enemy.EnemyAnimator.SetTrigger("IsHit");
            enemy.Health--;
            enemy.HitSFX.Play();
            if (enemy.Health < 1)
            {
                enemy.EnemyAnimator.SetBool("IsDead", true);
                enemy.SwitchState(enemy.DeadState);
            }
        }
    }
    public override void OnTriggerEnter(EnemyStateManager enemy, Collider other)
    {

    }
    public override void OnTriggerExit(EnemyStateManager enemy, Collider other)
    {

    }
}
