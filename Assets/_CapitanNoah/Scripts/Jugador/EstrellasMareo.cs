using System.Collections.Generic;
using UnityEngine;

// Estrellas girando sobre la cabeza del Capitan mientras esta mareado.

public class EstrellasMareo : MonoBehaviour
{
    public GameObject estrella;
    public int cantidad = 3;
    public float radio = 0.15f;
    public float velocidadGiro = 220f;
    public float alturaOnda = 0.03f;
    public float giroPropio = 360f;

    private readonly List<Transform> estrellas = new List<Transform>();
    private float angulo;

    void Awake()
    {
        if (estrella == null) return;

        estrella.SetActive(false);
        for (int i = 0; i < cantidad; i++)
        {
            GameObject copia = Instantiate(estrella, transform);
            copia.name = "Estrella_" + (i + 1);
            copia.SetActive(true);
            estrellas.Add(copia.transform);
        }
    }

    void Update()
    {
        angulo += velocidadGiro * Time.deltaTime;

        // Se calcula en el mundo (no en el hueso del Capitan)
        Vector3 centro = transform.position;
        for (int i = 0; i < estrellas.Count; i++)
        {
            float a = (angulo + 360f / estrellas.Count * i) * Mathf.Deg2Rad;
            float onda = Mathf.Sin(Time.time * 4f + i) * alturaOnda;
            estrellas[i].position = centro + new Vector3(Mathf.Cos(a) * radio, onda, Mathf.Sin(a) * radio);
            estrellas[i].Rotate(Vector3.up, giroPropio * Time.deltaTime, Space.World);
        }
    }
}