using UnityEngine;

public class WinZone : MonoBehaviour
{
    public GameObject winText;

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name == "Ball")
        {
            winText.SetActive(true);
        }
    }
}