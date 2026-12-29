using Unity.Netcode;
using UnityEngine;

public class ConsumableItem : Item
{
    [SerializeField] private ConsumableData _consumableData;
    public int _amountUpgrade;
    [SerializeField] private InventoryUI _inventoryUi;

    public override void OnNetworkSpawn()
    {
       /* Debug.Log(
$"CONSUMABLE SPAWN\n" +
$"Nombre: {name}\n" +
$"IsServer: {IsServer}\n" +
$"IsClient: {IsClient}\n" +
$"IsOwner: {IsOwner}\n" +
$"IsSpawned: {NetworkObject.IsSpawned}\n" +
$"NetworkObjectId: {NetworkObject.NetworkObjectId}"
);*/
    }

    public override bool ItemAction(NetworkObject PlayerNet)
    {

        Player PlayerP = PlayerNet.GetComponent<Player>();
        Inventory _playerInventory = PlayerNet.GetComponent<Inventory>();
        PlayerStats _playerStats = PlayerNet.GetComponent<PlayerStats>();

        if (_consumableData._consumableType.ToString() == "Regenerate")
        {
            if (PlayerP.getlives() >= 100)
            {
                Debug.Log("NO se usa el item");
                return false;
            }
            else
            {
                Debug.Log("SI se usa el item");

                PlayerP.setlives(_consumableData.amount);
                _playerInventory.UpdateItem(_itemData, 1);
                return true;
            }
        }
        else 
        {

            if (_playerStats != null && _playerStats.GetAttributes().ContainsKey(_consumableData.attributeType.ToString()))
            {
                _playerStats.UpgradeAttributes(_consumableData.attributeType.ToString(), _consumableData.amount);
                _playerStats.BuffAttributes(_consumableData.attributeType.ToString(), _consumableData.amount);
                Debug.Log("Suma la cantidad de: " + _consumableData.amount + " cantidad a: " + _consumableData.attributeType.ToString());
                _playerInventory.UpdateItem(_itemData, 1);
            }


            /*if (PlayerP.GetAttributes().ContainsKey(_consumableData.attributeType.ToString()))
            {
                PlayerP.UpgradeAttributes(_consumableData.attributeType.ToString(), _consumableData.amount);

                PlayerP.BuffAttributes(_consumableData.attributeType.ToString(), _consumableData.amount);
                Debug.Log("Suma la cantidad de: "+ _consumableData.amount + " cantidad a: "+ _consumableData.attributeType.ToString());
                _playerInventory.UpdateItem(_itemData, 1);
            }*/
            return true;
        }
    }
} 
    
  


