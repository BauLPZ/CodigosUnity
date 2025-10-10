using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Movement : MonoBehaviour
{
    [Header("velocidad")]
    [SerializeField] float Velocidad;

    [Header("Salto")]
    [SerializeField] float Salto;
    public bool Autobool = true;

    private Rigidbody rb;
    private bool tocandoPared = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }
    void Update()
    {
        if (Autobool)
        {
            float x = Input.GetAxis("Horizontal");
            float z = Input.GetAxis("Vertical");

            Vector3 movimiento = new Vector3(x, 0, z);
            transform.Translate(movimiento * Time.deltaTime * Velocidad);

            if (Input.GetKeyDown(KeyCode.Space) && tocandoPared)
            {
                Vector3 salto = new Vector3(0, Salto, 0);
                rb.AddForce(salto, ForceMode.Impulse);
            }
        }
    }
    void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("piso"))
        {
            tocandoPared = true;
        }
    }
    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("piso"))
        {
            tocandoPared = false;
        }
    }
}
