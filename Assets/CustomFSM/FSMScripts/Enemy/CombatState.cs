using UnityEngine;
using UnityEngine.AI;

[System.Serializable]
public class CombatState : State
{
    public NavMeshAgent agent;
    public Transform target;
    public EnemyShoot shoot;

    public float attackRange = 6;
    public float timeToAttack = .5f;
    public float rotationSpeed = 5;
    private float attackTimer;


    public override void OnEnter()
    {
        //Si es la primera cez que entra al estado, busca al jugador por tag
        if(target == null)
            target = GameObject.FindWithTag("Player").transform;

        //Cambiar la stoppingDistance por el rango de ataque para que pare cuando ataca
        agent.stoppingDistance = attackRange;
    }
    public override TransitionType OnUpdate()
    {
        agent.SetDestination(target.position);

        //Comprobar si está en la distancia de ataque
        Vector3 targetDir = target.position - agent.transform.position;

        targetDir.y = 0;    

        if(targetDir.sqrMagnitude <= attackRange * attackRange)
        {
            Shoot();
        }

        //Mirar hacia el objetivo
        LookAtPlayer(targetDir);

        //Si se queda sin balas, sale del estado con transición SALIR DEL COMBATE
        if(shoot.currentAmmo <= 0)
        {
            return TransitionType.OutOfCombat;
        }

        return TransitionType.None;
    }

    public override void OnExit()
    {
        //Devolver la stoppingDistance a su valor original
        agent.stoppingDistance -= attackRange;
    }

    void Shoot()
    {
        if(Time.time >= attackTimer)
        {
            attackTimer = Time.time + timeToAttack;
            //Hacer pium pium
            shoot.ShootAtTarget(target);
        }
    }

    void LookAtPlayer(Vector3 playerDir)
    {
        //Calcular la rotación y rotar para mirar al jugador
        Quaternion rotation = Quaternion.LookRotation(playerDir);
        agent.transform.rotation = Quaternion.Slerp(agent.transform.rotation, rotation, Time.deltaTime * rotationSpeed);
    }
}
