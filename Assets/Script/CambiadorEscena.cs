using UnityEngine;
using UnityEngine.SceneManagement; // Necesario para gestionar escenas

public class CambiadorEscenas : MonoBehaviour
{
    // Nombre de la escena a la que quieres ir
    [SerializeField] private string nombreEscenaDestino = "AppPrincipal";

    /// <summary>
    /// Método público para llamar desde un botón de la UI o un evento de VR.
    /// </summary>
    public void CambiarEscena()
    {
        // Carga la escena por su nombre
        SceneManager.LoadScene(nombreEscenaDestino);
    }

    /// <summary>
    /// Método por si prefieres usar el índice de la escena en Build Settings.
    /// </summary>
    public void CambiarEscenaPorIndice(int indice)
    {
        SceneManager.LoadScene(indice);
    }
}
