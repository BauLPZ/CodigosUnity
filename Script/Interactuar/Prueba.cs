using UnityEngine;

public class Prueba : MonoBehaviour
{
    [SerializeField] bool subir = false;
    [SerializeField] GameObject objeto;
    [SerializeField] float Distancia = 10f;
    [SerializeField] float velocidad = 2f;
    void Start()
    {
        Vector3 posicion = objeto.transform.position;
    }
    // Update is called once per frame
    void Update()
    {
        if (subir && objeto.transform.position.y < Distancia) {
            objeto.transform.Translate(Vector3.up * Time.deltaTime * velocidad);
        }
    }
}
