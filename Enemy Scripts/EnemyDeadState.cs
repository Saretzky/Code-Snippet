using UnityEngine;

public class EnemyDeadState : EnemyBaseState
{
    public override void EnterState(EnemyStateManager enemy)
    {
        enemy.EnemyLeftHand.enabled = false;
        enemy.EnemyRightHand.enabled = false;

        enemy.DespawnTimer = 0f;

        enemy.Agent.isStopped = true;

        enemy.DeadSFX.Play();
    }

    public override void UpdateState(EnemyStateManager enemy)
    {
        enemy.DespawnTimer += Time.deltaTime;
        if (enemy.DespawnTimer > enemy.EnemyConfig.DespawnTimer)
        {
            enemy.gameObject.SetActive(false);
        }

    }

    public override void OnCollisionEnter(EnemyStateManager enemy, Collision collision)
    {

    }

    public override void OnTriggerEnter(EnemyStateManager enemy, Collider other)
    {

    }

    public override void OnTriggerExit(EnemyStateManager enemy, Collider other)
    {

    }
}
