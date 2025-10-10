using UnityEngine;

public class Prueba : MonoBehaviour
{
    [SerializeField] bool subir = false;
    [SerializeField] GameObject objeto;
    [SerializeField] float distancia = 10f;
    [SerializeField] float velocidad = 2f;
    void Start()
    {
        Vector3 posicion = objeto.transform.position;
    }
    // Update is called once per frame
    void Update()
    {
        if (subir && objeto.transform.position.y < distancia) {
            objeto.transform.Translate(Vector3.up * Time.deltaTime * velocidad);
        }
    }
}
