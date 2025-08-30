using UnityEngine;

public class AbrirEnlace2 : MonoBehaviour
{
    public string url;

    public void AbrirSitio2()
    {
        Application.OpenURL("https://www.outlook.com");
    }
}