using UnityEngine;



public class EnemyWanderState : EnemyBaseState
{
    private float mProxSqr;
    private Transform[] mWaypoints;
    private int mCurrentWaypoint;

    public Transform CurrentWaypoint => mWaypoints[mCurrentWaypoint];

    private void GetWaypoints(EnemyStateManager enemy)
    {
        var potentialWaypoints = enemy.WaypointContainer.GetComponentsInChildren<Transform>();
        mWaypoints = new Transform[potentialWaypoints.Length - 1];

        for (int i = 1; i < potentialWaypoints.Length; i++)
        {
            mWaypoints[i - 1] = potentialWaypoints[i];
        }
    }

    public override void EnterState(EnemyStateManager enemy)
    {
        enemy.EnemyLeftHand.enabled = false;
        enemy.EnemyRightHand.enabled = false;

        enemy.LoseAggro.enabled = false;

        enemy.Aggro.enabled = true;
        enemy.Aggro.radius = enemy.EnemyConfig.AggroRadius;
        enemy.Aggro.center = enemy.EnemyConfig.AggroDistance;

        enemy.Agent.isStopped = false;
        enemy.Agent.speed = enemy.EnemyConfig.WanderSpeed;

        GetWaypoints(enemy);
        mCurrentWaypoint = 0;
        mProxSqr = enemy.EnemyConfig.WaypointProx * enemy.EnemyConfig.WaypointProx;
    }

    private void CheckWaypointPosition(Vector3 relativeWaypointPos)
    {
        if (relativeWaypointPos.sqrMagnitude < mProxSqr)
        {
            mCurrentWaypoint++;
        }

        if (mCurrentWaypoint == mWaypoints.Length)
        {
            mCurrentWaypoint = 0;
        }
    }

    public override void UpdateState(EnemyStateManager enemy)
    {
        var waypointPosition = mWaypoints[mCurrentWaypoint].position;
        var relativeWaypointPos = enemy.transform.InverseTransformPoint(new Vector3(waypointPosition.x, enemy.transform.position.y, waypointPosition.z));
        
        enemy.Agent.SetDestination(waypointPosition);

        CheckWaypointPosition(relativeWaypointPos);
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
        if (other.gameObject.layer == 3)
        {
            enemy.SwitchState(enemy.ChaseState);
        }
    }

    public override void OnTriggerExit(EnemyStateManager enemy, Collider other)
    {

    }
}
