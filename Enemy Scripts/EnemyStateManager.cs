using UnityEngine;
using UnityEngine.AI;

public class EnemyStateManager : MonoBehaviour
{
    [SerializeField] private EnemyData mEnemyConfig = null;
    [SerializeField] private GameObject mWaypointContainer = null;
    [SerializeField] private NavMeshAgent mAgent = null;
    [SerializeField] private SphereCollider mLoseAggro = null;
    [SerializeField] private SphereCollider mAggro = null;
    [SerializeField] private Animator mEnemyAnimator = null;
    [SerializeField] private BoxCollider mEnemyRightHand = null;
    [SerializeField] private BoxCollider mEnemyLeftHand = null;
    [SerializeField] private AudioSource mHitSFX = null;
    [SerializeField] private AudioSource mDeadSFX = null;

    private Transform mPlayerLocation; 
    private int mHealth;
    private float mDespawnTimer;

    private EnemyBaseState mCurrentState;
    private EnemyWanderState mWanderState = new EnemyWanderState();
    private EnemyChaseState mChaseState = new EnemyChaseState();
    private EnemyAttackState mAttackState = new EnemyAttackState();
    private EnemyDeadState mDeadState = new EnemyDeadState();

    public EnemyData EnemyConfig => mEnemyConfig;
    public EnemyWanderState WanderState => mWanderState;
    public EnemyChaseState ChaseState => mChaseState;
    public EnemyAttackState AttackState => mAttackState;
    public EnemyDeadState DeadState => mDeadState;
    public Transform PlayerLocation => mPlayerLocation;
    public AudioSource HitSFX => mHitSFX;
    public AudioSource DeadSFX => mDeadSFX;

    public GameObject WaypointContainer { get { return mWaypointContainer; } set { mWaypointContainer = value; } }
    public NavMeshAgent Agent { get { return mAgent; } set { mAgent = value; } }
    public SphereCollider LoseAggro { get {  return mLoseAggro; } set { mLoseAggro = value; } }
    public SphereCollider Aggro { get { return mAggro; } set { mAggro = value; } }
    public Animator EnemyAnimator { get { return mEnemyAnimator; } set { mEnemyAnimator = value; } }
    public BoxCollider EnemyRightHand { get { return mEnemyRightHand; } set { mEnemyRightHand = value; } }
    public BoxCollider EnemyLeftHand { get { return mEnemyLeftHand; } set { mEnemyLeftHand = value; } }
    public int Health { get { return mHealth; } set { mHealth = value; } }
    public float DespawnTimer { get {  return mDespawnTimer; } set { mDespawnTimer = value; } }

    private void Start()
    {
        mPlayerLocation = GameObject.Find("Player").transform;
        Health = EnemyConfig.MaxHealth;
        mCurrentState = WanderState;
        mCurrentState.EnterState(this);
        EnemyAnimator.SetBool("IsDead", false);
    }
    
    private void Update()
    {
        EnemyAnimator.SetFloat("Speed", mAgent.velocity.magnitude);
        mCurrentState.UpdateState(this);
    }

    private void OnCollisionEnter(Collision collision)
    {
        mCurrentState.OnCollisionEnter(this, collision);
    }

    private void OnTriggerEnter(Collider other)
    {
        mCurrentState.OnTriggerEnter(this, other);
    }

    private void OnTriggerExit(Collider other)
    {
        mCurrentState.OnTriggerExit(this, other);
    }

    public void SwitchState(EnemyBaseState state)
    {
        mCurrentState = state;
        state.EnterState(this);
    }
}
