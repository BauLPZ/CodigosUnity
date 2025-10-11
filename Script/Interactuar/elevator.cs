using System.Collections;
using UnityEngine;

public class Elevator : InteractClass
{
    public bool Arriba = false; // false = abajo, true = arriba
    public GameObject Suelo;

    [SerializeField] float DistanciaArriba = 5f;
    [SerializeField] float DistanciaAbajo = 0f;
    [SerializeField] float Velocidad = 2f;
    [SerializeField] float delay = 2f;
    private bool puedeInteractuar = true;

    private bool moviendo = false;
    private float destinoY;

    void Start()
    {
        destinoY = Suelo.transform.position.y;
        if (Mathf.Abs(Suelo.transform.position.y - DistanciaArriba) < 0.01f)
            Arriba = true;
        else
            Arriba = false;
    }

    public override void Interactuar()
    {
        if (!puedeInteractuar || moviendo)
            return;

        if (Arriba)
            destinoY = DistanciaAbajo;
        else
            destinoY = DistanciaArriba;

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
                Suelo.transform.position.x,nuevaY,Suelo.transform.position.z
            );

            if (Mathf.Abs(Suelo.transform.position.y - destinoY) < 0.01f)
            {
                Suelo.transform.position = new Vector3(
                    Suelo.transform.position.x,
                    destinoY,
                    Suelo.transform.position.z
                );
                moviendo = false;
                Arriba = destinoY == DistanciaArriba;
            }
        }
    }

    IEnumerator Esperar()
    {
        yield return new WaitForSeconds(delay);
        puedeInteractuar = true;
    }
}

