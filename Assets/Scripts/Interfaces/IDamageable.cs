using Unity.Netcode;
using UnityEngine;

public interface IDamageable
{
    void TakeDamage(int amount, NetworkObject playerObject); // Usamos este metodo en public para que pueda ser llamado y bajar vida.
}
