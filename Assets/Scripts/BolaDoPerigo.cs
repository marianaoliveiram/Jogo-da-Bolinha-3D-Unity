using UnityEngine;

public class BolaDoPerigo : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
            FindObjectOfType<GameManager>().ReiniciarPartida();
        }
    }
}
