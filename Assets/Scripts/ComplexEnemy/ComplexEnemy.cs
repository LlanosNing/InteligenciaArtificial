using UnityEngine;

public class ComplexEnemy : MonoBehaviour
{
    [SerializeField] private Transform target;
    [Header("COMBAT")]
    //Distancia en la cual empieza a estar en rango de "combate" y moverse alrededor poco a poco
    [SerializeField] private float combatRange = 3;

    private void OnDrawGizmos()
    {
        if(target != null)
        {
            Gizmos.color = Color.rebeccaPurple;
            Gizmos.DrawWireSphere(target.position, combatRange);
        }
    }
}
