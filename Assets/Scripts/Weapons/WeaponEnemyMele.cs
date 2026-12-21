using Unity.Netcode;
using UnityEngine;

public class WeaponEnemyMele : MonoBehaviour
{
    [SerializeField]private int _damage;
    [SerializeField]private NetworkObject _enemyNet;

    private void OnTriggerEnter(Collider other)
    {
       Player player = other.GetComponent<Player>();

        if (player != null && player.GetStateDie() == false)
        {
            player.TakeDamage(_damage,_enemyNet);
        }
    }

    void Update()
    {
        
    }
}
