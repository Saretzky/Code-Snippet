using UnityEngine;

public class EnemyChaseState : EnemyBaseState
{
    public override void EnterState(EnemyStateManager enemy)
    {
        enemy.EnemyLeftHand.enabled = false;
        enemy.EnemyRightHand.enabled = false;

        enemy.Aggro.enabled = false;

        enemy.LoseAggro.enabled = true;
        enemy.LoseAggro.radius = enemy.EnemyConfig.LoseAggroRadius;

        enemy.Agent.speed = enemy.EnemyConfig.ChaseSpeed;
        enemy.Agent.isStopped = false;
    }

    public override void UpdateState(EnemyStateManager enemy)
    {
        var playerLocation = enemy.PlayerLocation.position;
        var enemyProximity = Vector3.Distance(enemy.transform.position, playerLocation);
        if (enemyProximity > enemy.EnemyConfig.AttackDistance)
        {
            enemy.Agent.SetDestination(playerLocation);
        }
        else
        {
            enemy.SwitchState(enemy.AttackState);
        }
    }

    public override void OnCollisionEnter(EnemyStateManager enemy, Collision collision)
    {
        if (collision.gameObject.layer == 9)
        {
            enemy.EnemyAnimator.SetTrigger("IsHit");
            enemy.Health--;
            enemy.HitSFX.Play();
            Debug.Log(enemy.Health);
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
        if (other.gameObject.layer == 3)
        {
            enemy.SwitchState(enemy.WanderState);
        }
    }
}
