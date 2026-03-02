using UnityEngine;

public class EnemigoVR : MonoBehaviour
{
    [Header("Configuración")]
    [SerializeField] private GameObject efectoParticulas; // Arrastra aquí tu prefab de partículas
    [SerializeField] private float vida = 1f;

    // Este método se activa cuando algo con un Trigger (tu espada) lo toca
    private void OnTriggerEnter(Collider other)
    {
        // Verifica si lo que le pegó tiene el tag "Espada"
        if (other.CompareTag("Espada"))
        {
            RecibirDaño(1f);
        }
    }

    public void RecibirDaño(float cantidad)
    {
        vida -= cantidad;

        if (vida <= 0)
        {
            Morir();
        }
    }

    void Morir()
    {
        // --- LÍNEA NUEVA ---
        if (ContadorMuñeca.instancia != null)
        {
            ContadorMuñeca.instancia.SumarEliminacion();
        }
        // ------------------

        if (efectoParticulas != null)
        {
            Instantiate(efectoParticulas, transform.position, Quaternion.identity);
        }
        Destroy(gameObject);
    }
}
