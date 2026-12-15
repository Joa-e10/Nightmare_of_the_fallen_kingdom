using UnityEngine;

public class CheckPoint : MonoBehaviour
{
    [SerializeField] private Transform _checkPoint;

    private void OnTriggerEnter(Collider other)
    {
        Player player = other.GetComponent<Player>();

        if (player != null) 
        {
            Debug.Log("Colisiono el player con el pozo");
            player.SetRespawnPoint(_checkPoint);
        }
    }
}
