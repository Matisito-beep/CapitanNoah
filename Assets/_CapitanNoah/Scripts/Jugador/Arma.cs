using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;


[RequireComponent(typeof(Collider))]
public class Arma : MonoBehaviour
{
    [Header("Estadisticas arma")]
    public float danio = 25f;
    public bool danioActivo = false;

    // Último objetivo golpeado 
    public ObjetivoGolpe objetivo;

    public UnityEvent<ObjetivoGolpe> alGolpear;

    private ObjetivoGolpe duenio;
    private readonly HashSet<ObjetivoGolpe> golpeadosEnEsteAtaque = new HashSet<ObjetivoGolpe>();

    void Awake()
    {
        GetComponent<Collider>().isTrigger = true;
        // Noah nunca se golpea a sí mismo
        duenio = GetComponentInParent<ObjetivoGolpe>();
    }

    void OnTriggerEnter(Collider other) { IntentarGolpear(other); }

    // Por si el enemigo ya estaba dentro de la espada cuando se activo el daño
    void OnTriggerStay(Collider other) { IntentarGolpear(other); }

    private void IntentarGolpear(Collider other)
    {
        // Si no esta activo el daño del arma, termino la deteccion
        if (danioActivo == false) return;

        ObjetivoGolpe golpeado = other.GetComponentInParent<ObjetivoGolpe>();
        if (golpeado == null || golpeado == duenio) return;

        // Cada ataque golpea una sola vez a cada enemigo
        if (golpeadosEnEsteAtaque.Contains(golpeado)) return;
        golpeadosEnEsteAtaque.Add(golpeado);

        objetivo = golpeado;
        golpeado.RecibirGolpe(danio);
        alGolpear.Invoke(golpeado);
    }

    public void SetDanioActivo(bool valor)
    {
        danioActivo = valor;
        if (valor == true)
            golpeadosEnEsteAtaque.Clear();
    }
}