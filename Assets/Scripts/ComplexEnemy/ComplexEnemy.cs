using UnityEngine;
using UnityEngine.AI;

public enum EnemyState
{
    Combat, Attacking, Blocking
}
public class ComplexEnemy : MonoBehaviour
{
    [SerializeField] private Transform target;
    [Header("COMBAT")]
    public EnemyState state;
    //Distancia en la cual empieza a estar en rango de "combate" y moverse alrededor poco a poco
    [SerializeField] private float combatRange = 3;
    //Posibles valores de rotación para calcular la posición alrededor del objetivo
    [SerializeField] private int[] rotationAroundValues = new int[] {-5,5,-10,10,-15,15};
    [SerializeField] private float lookAtTargetSpeed = 4;
    //Tiempo que espera antes de moverse alrededor de un objetivo
    [SerializeField] private Vector2 moveAroundTimeInterval = new Vector2(1.5f, 2);
    //Velocidad del agente cuando se impulsa para atacar
    [SerializeField] private float attackImpulseSpeed = 10;
    //Velocidad del agente por defecto cuando está en combate
    [SerializeField] private float combatMovementSpeed = 1.5f;
    //Distancia a la que se parará cuando se impulse para atacar
    [SerializeField] private float attackStopDistance = 1.5f;
    //Tiempo de espera aleatorio antes de atacar
    [SerializeField] private Vector2 attackTimeInterval = new Vector2(2, 3);
    [SerializeField] private float blockChance = .5f;

    private float timeToMoveAround;
    private float timeToAttack;

    private NavMeshAgent agent;
    private PlayerAttackDetector attackDetector;
    private Animator anim;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        attackDetector = GetComponent<PlayerAttackDetector>();
        anim = GetComponent<Animator>();
        //No queremos que el agente se mire hacia donde se mueve mientras está en combate
        agent.updateRotation = false;
        agent.speed = combatMovementSpeed;
        //Para que no ataque nada más empezar el combate, se inicializa el timer
        timeToAttack = Time.time + Random.Range(attackTimeInterval.x, attackTimeInterval.y);
    }

    private void Update()
    {
        switch (state)
        {
            //COMBATE
            case EnemyState.Combat:
                MoveAroundTarget();
                LookAtTarget();
                TryToAttack();
                DetectPlayerAttacks();
                break;

            //ATACANDO
            case EnemyState.Attacking:
                break;

            //BLOQUEA BLOQUEA
            case EnemyState.Blocking:
                break;
        }

        MoveAroundTarget();
    }
    void LookAtTarget()
    {
        Vector3 dirToTarget = target.position - transform.position;
        dirToTarget.y = 0;
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dirToTarget.normalized), Time.deltaTime * lookAtTargetSpeed);
    }

    Vector3 CalculatePositionAround()
    {
        Vector3 dirFromTarget = transform.position - target.position;
        dirFromTarget.y = 0;
        //Calcular una rotación aleatoria dentro de los valores posibles
        int rotationAmount = rotationAroundValues[Random.Range(0, rotationAroundValues.Length)];
        //Rotar la direccíón para calcular una nueva posición alrededor del objetivo
        dirFromTarget = Quaternion.Euler(0, rotationAmount, 0) * dirFromTarget;
        //Calcular la posición exacta alrededor del objetivo, más cerca o más lejos
        Vector3 positionAround = dirFromTarget.normalized * Random.Range(combatRange -1, combatRange);
        //Añadirle la posición del objetivo para que sea respecto a él y no respecto al 0,0,0
        positionAround += target.position;
        return positionAround;
    }

    void MoveAroundTarget()
    {
        if(Time.time >= timeToMoveAround)
        {
            timeToMoveAround = Time.time + Random.Range(moveAroundTimeInterval.x, moveAroundTimeInterval.y);
            agent.SetDestination(CalculatePositionAround());
        }
    }

    void TryToAttack()
    {
        if(Time.time >= timeToAttack)
        {
            Attack();
        }
    }

    void Attack()
    {
        //Cambiar estado a ATACANDO
        state = EnemyState.Attacking;
        Vector3 dirToTarget = transform.position - target.position;
        dirToTarget.y = 0;
        //Calcular una posición cercana al objetivo pero sin llegar a ser la misma para que no se choque
        Vector3 attackDestination = target.position + dirToTarget.normalized * attackStopDistance;
        //Cambiar la velocidad para simular el impulso y moverlo a la posición cercana
        agent.speed = attackImpulseSpeed;
        agent.SetDestination(attackDestination);
        //Animación de ataque
        anim.SetTrigger("Attack");
    }

    public void EndAttack()
    {
        //Cambiar estado a COMBAT
        state = EnemyState.Combat;
        agent.speed = combatMovementSpeed;
        //Cuando ha terminado de atacar, vuelve a inicializar el timer de ataque
        timeToAttack = Time.time + Random.Range(attackTimeInterval.x, attackTimeInterval.y);
    }
    
    void DetectPlayerAttacks()
    {
        //Comprueba si detecta algún ataque del jugador
        bool attackDetected = attackDetector.Detect();
        if(attackDetected == true)
        {
            TryBlockAttack();
        }
    }

    void TryBlockAttack()
    {
        //Calcula si bloquea el ataque o no
        if(Random.Range(0f, 1f) <= blockChance)
        {
            //Cambiamos el estado a BLOQUEANDO
            state = EnemyState.Blocking;
            //Activar la animación de bloqueo
            anim.SetTrigger("Block");
        }
    }

    void EndBlocking()        
    {
        //Cambiamos el estado a COMBATE
        state = EnemyState.Combat;
        Attack();
    }

    private void OnDrawGizmos()
    {
        if(target != null)
        {
            //Rango de combate
            Gizmos.color = Color.yellowGreen;
            Gizmos.DrawWireSphere(target.position, combatRange);

            //Distancia de ataque cuando se acerca
            Gizmos.color = Color.hotPink;
            Gizmos.DrawWireSphere(target.position, attackStopDistance);
        }
    }
}
