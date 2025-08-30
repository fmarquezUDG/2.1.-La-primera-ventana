using UnityEngine;

public class AbrirEnlace3 : MonoBehaviour
{
    public string url;

    public void AbrirSitio3()
    {
        Application.OpenURL("https://www.yahoo.com.mx");
    }
}