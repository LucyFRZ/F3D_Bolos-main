using UnityEngine;

public class BallController : MonoBehaviour
{
    public float fuerza = 500f;
    public float fuerzaExplosion = 700f;
    public float radioExplosion = 5f;

    private Rigidbody rb;
    private bool lanzada = false;

 
    public Vector3 initialPosition; 
    public Vector3 initialVelocity; 
    public float resetY = -5f;

    public float launchForce = 10f; 
    private Vector3 launchDirection;

    void Start()
    {
       
        rb = GetComponent<Rigidbody>();
        initialPosition = transform.position;
        initialVelocity = rb.linearVelocity;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            SetLaunchDirection();
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            LaunchBall();
        }
        
        if (Input.GetKeyDown(KeyCode.Space) && !lanzada)
        {
            Lanzar();
        }
        if (transform.position.y < resetY)
        {
            ResetBall();
        }
    }
    void SetLaunchDirection()
    {
       
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            
            launchDirection = (hit.point - transform.position).normalized;
            Debug.DrawLine(transform.position, hit.point, Color.red, 2f); 
        }
    }

    void LaunchBall()
    {
        rb.AddForce(launchDirection * launchForce, ForceMode.Impulse);
    }

    void Lanzar()
    {
        rb.AddForce(transform.forward * fuerza);
        lanzada = true;
    }
        private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Bolo"))
        {
            Explosión();
        }

        if (collision.gameObject.name.StartsWith ("ResetPoint"))
        {
            ResetBall();
        }
    }
    void Explosión()
    {
        Collider[] objetos = Physics.OverlapSphere(transform.position, radioExplosion);

        foreach (Collider col in objetos)
        {
            Rigidbody rb = col.GetComponent<Rigidbody>();

            if (rb != null)
            {
                rb.AddExplosionForce(fuerzaExplosion, transform.position, radioExplosion, 2f);
            }
        }
    }
    void ResetBall()
    {

        transform.position = initialPosition;

        rb.linearVelocity = Vector3.zero;

        rb.AddForce(initialVelocity, ForceMode.VelocityChange);
    }

}