using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class WeaponPlayerMele : MonoBehaviour
{
    [SerializeField] private NetworkObject _playerNet;
    [SerializeField] private PlayerStats _playerStats;
    private int _damageWeapon = 0;
    private void DamageUpgrades()
    {
        if (_playerStats == null) return;

        foreach (KeyValuePair<string, int> attribute in _playerStats.GetAttributes())
        {
            if (attribute.Key == "Attack")
            {
                _damageWeapon = _damageWeapon + attribute.Value;
            }
            else
            {
                Debug.Log("El atributo: " + attribute.Key + "no coincide.");
            }
        }
    }

    private void OnTriggerEnter(Collider collision)
    {
        Debug.Log("La colision esta entrando");
        var damageable = collision.gameObject.GetComponent<IDamageable>();

        if (damageable != null && collision.gameObject.tag != "Player")
        {
            DamageUpgrades();
            damageable.TakeDamage(_damageWeapon, _playerNet);
            _damageWeapon = 0;
        }
    }

    void Update()
    {
        
    }
}