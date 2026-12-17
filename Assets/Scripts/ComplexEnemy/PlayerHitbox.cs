using UnityEngine;

public class PlayerHitbox : MonoBehaviour
{
    private SimplePlayer simplePlayer;

    private void Start()
    {
        simplePlayer = GetComponentInParent<SimplePlayer>();
    }

    private void OnTriggerEnter(Collider other)
    {
        //Si detecta a un ComplexEnemy, intenta hacerle daño
        if (other.TryGetComponent(out ComplexEnemy enemy))
        {
            //Si el enemigo está bloquiando, comprueba si le ataca por la espalda o no
            if (enemy.state == EnemyState.Blocking)
            {
                Vector3 dirFromEnemy = transform.position - enemy.transform.position;
                if (Vector3.Dot(dirFromEnemy.normalized, enemy.transform.forward) > 0)
                {
                    simplePlayer.GetBlocked();
                }
            }
        }
    }
}
