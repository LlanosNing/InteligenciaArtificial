using UnityEngine;

[System.Serializable]
public class RecoveringState : State
{
    public Vector2 recoverTimeInterval = new Vector2Int(2, 4);
    public Transform transform;
    public float recoveringSpeed = 200;
    public GameObject afterRecoverPrefab;
    private float recoveryEndTime;
    public EnemyShoot shoot;

    public override void OnEnter()
    {
        //Inicializar el timer con un tiempo aleatorio
        recoveryEndTime = Time.time + Random.Range(recoverTimeInterval.x, recoverTimeInterval.y);
    }

    public override TransitionType OnUpdate()
    {
        if (Time.time >= recoveryEndTime)
        {
            //Crear un objeto de recuperación terminado
            GameObject.Instantiate(afterRecoverPrefab, transform.position - Vector3.up, transform.rotation);
            //Terminar con una transición de TIEMPO FINALIZADO
            return TransitionType.Timeout;
        }

        //Dar vueltas
        transform.Rotate(0, recoveringSpeed * Time.deltaTime, 0);

        return TransitionType.None;
    }

    public override void OnExit()
    {
        //Cuando ha terminado de recuperarse, recarga la munición
        shoot.Reload();
    }
}
    
   

