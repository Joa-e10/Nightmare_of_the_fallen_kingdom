using Unity.Netcode;
using UnityEngine;

public class EquippableItem : Item
{
    public Transform _playerT;
    public string _bodyPart;
    public GameObject _itemPrefab;
    public uint _itemId;
    private EquippableData _equipData;

    public override void OnNetworkSpawn()
    {
        _itemPrefab = _itemData._itemPrefab;

       /* Debug.Log(
    $"EQUIPPABLE SPAWN\n" +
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
        Inventory inventoryPlayer = PlayerNet.GetComponent<Inventory>();
        _equipData = _itemData as EquippableData;
        _bodyPart = _equipData.bodyPart;

        string nameAttribute = _equipData.enhancedAttribute.ToString();
        inventoryPlayer.Equip(_equipData, _equipData._name, PlayerNet);
        Debug.Log("Tenemos nuevo valor!! para: " + nameAttribute);

        return true;
    }
}
       
    

