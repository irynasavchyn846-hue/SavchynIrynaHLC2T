using UnityEngine;
using TMPro; // Necesario para TextMeshPro

public class ContadorMuñeca : MonoBehaviour
{
    public static ContadorMuñeca instancia; // Para acceder desde otros scripts

    [SerializeField] private TextMeshProUGUI textoUI;
    private int enemigosEliminados = 0;

    void Awake()
    {
        // Creamos un "Singleton" sencillo para llamarlo fácilmente
        if (instancia == null) instancia = this;
    }

    public void SumarEliminacion()
    {
        enemigosEliminados++;
        ActualizarTexto();
    }

    void ActualizarTexto()
    {
        textoUI.text = "Eliminados: " + enemigosEliminados;
    }
}