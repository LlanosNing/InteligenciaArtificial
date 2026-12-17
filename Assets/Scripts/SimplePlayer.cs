using UnityEngine;


//Esto sirve para que un componente no se pueda eliminar porque es REQUERIDO 
[RequireComponent (typeof(Rigidbody))]
public class SimplePlayer : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 4;
    private Animator anim;
    private Rigidbody rb;

    private Vector3 input;

    private void Start()
    {
         anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        input.x = Input.GetAxisRaw("Horizontal");
        input.z = Input.GetAxisRaw("Vertical");

        if (Input.GetMouseButtonDown(0))
        {
            anim.SetTrigger("Attack");
        }

        if(input.sqrMagnitude > 0.1f)
        {
            transform.rotation = Quaternion.LookRotation(input);
        }
    }
    private void FixedUpdate()
    {
        Vector3 movement = input.normalized * moveSpeed;
        movement.y = rb.linearVelocity.y;
        rb.linearVelocity = movement;
    }

    //El enemigo es muy listo y sabe bloquear :(
    public void GetBlocked()
    {
        anim.SetTrigger("Blocked");
        Debug.Log("Bloquia");
    }
}
