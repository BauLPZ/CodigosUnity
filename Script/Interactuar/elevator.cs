using System.Collections;
using UnityEngine;

public class Elevator : InteractClass
{
    public bool Arriba = false;
    public GameObject Suelo;

    [SerializeField] float AlturaMovimiento = 5f; // cuánto se mueve hacia arriba
    [SerializeField] float Velocidad = 2f;
    [SerializeField] float delay = 2f;

    private bool puedeInteractuar = true;
    private bool moviendo = false;
    private float destinoY;
    private float posicionInicialY;

    void Start()
    {
        posicionInicialY = Suelo.transform.position.y;
        destinoY = posicionInicialY;
    }

    public override void Interactuar()
    {
        if (!puedeInteractuar || moviendo)
            return;

        // alternar destino relativo
        if (Arriba)
            destinoY = posicionInicialY;
        else
            destinoY = posicionInicialY + AlturaMovimiento;

        moviendo = true;
        puedeInteractuar = false;
        StartCoroutine(Esperar());
    }

    void Update()
    {
        if (moviendo)
        {
            float paso = Velocidad * Time.deltaTime;
            float nuevaY = Mathf.MoveTowards(Suelo.transform.position.y, destinoY, paso);
            Suelo.transform.position = new Vector3(
                Suelo.transform.position.x,
                nuevaY,
                Suelo.transform.position.z
            );

            if (Mathf.Abs(Suelo.transform.position.y - destinoY) < 0.01f)
            {
                Suelo.transform.position = new Vector3(
                    Suelo.transform.position.x,
                    destinoY,
                    Suelo.transform.position.z
                );
                moviendo = false;
                Arriba = destinoY > posicionInicialY;
            }
        }
    }

    IEnumerator Esperar()
    {
        yield return new WaitForSeconds(delay);
        puedeInteractuar = true;
    }
}
