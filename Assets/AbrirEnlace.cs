using UnityEngine;

public class AbrirEnlace1 : MonoBehaviour
{
    public string url;

    public void AbrirSitio1()
    {
        Application.OpenURL("https://www.facebook.com");
    }
}