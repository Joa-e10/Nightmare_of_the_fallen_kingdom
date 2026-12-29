using System;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.VisualScripting;
using UnityEngine;
public class Inventory : NetworkBehaviour
{
    [SerializeField] private Inventory _inventoryComponent;
    [SerializeField] private InventoryUI _inventoryUI;
    [SerializeField] private GameObject _itemSelected;
    private Item _currentItem;
    [SerializeField] private ItemData _currentItemData;
    public Dictionary<ItemData, int> _inventory = new Dictionary<ItemData, int>();
   // private Transform _transformPlayer;
    private bool _slotsFull;
    public int _limitSlots;
    public int _limitStack;
    [SerializeField] private Player _player;
    private GameObject _itemPrefab;
    [SerializeField] private List<string> _listEquiped = new List<string>();
    // private GameObject _itemEquiped;

    public static event Action<bool> OnInventory;
    public override void OnNetworkSpawn()
    {
            _inventoryUI = GameObject.Find("BackgroundInventory").GetComponent<InventoryUI>();

    }

    public List<string> GetListEquiped() 
    {
        return _listEquiped;
    }

    public Dictionary<ItemData, int> GetPlayerInventory() 
    {
        return _inventory;
    }

    public void CheckInventorySlots(int slotsActually) 
    {
        //Debug.Log("Slots Actually: "+slotsActually);

        if (slotsActually >= _limitSlots)
        {
            _slotsFull = true;
        }
        else 
        {
            _slotsFull = false;
        }
        //Debug.Log("Bool de Slots: " + _slotsFull);
    }

    public bool GetSlotsFull() 
    {
        return _slotsFull;
    }

    public void SetCurrentPickUp(Item currentItem) 
    {
        _currentItem = currentItem;
    }
    public void AddItem(ItemData itemName, int itemAmount) 
    {
        if (itemName == null) return;

        if (!_slotsFull)
        {
            if (_inventory.ContainsKey(itemName))
            {
                _inventory[itemName] += itemAmount;
               // Debug.Log("Suma cantidad a un item existente");
            }
            // Si no existe, lo agregamos como nuevo
            else
            {
                _inventory.Add(itemName, itemAmount);
                //Debug.Log("Agrega item nuevo");
            }
            _player.SetItemSaved(true);
        }
        else if (_inventory.ContainsKey(itemName))
        {
            if (itemName._type != ItemData.ItemType.equippable && _inventory[itemName] < _limitStack)
            {
                _inventory[itemName] += itemAmount;
                //Debug.Log("Suma cantidad a un item existente");
                _player.SetItemSaved(true);
            }
        }
        else
        {
            Debug.Log("INVENTARIO LLENO PAAA");
            _player.SetItemSaved(false);
        }
        _inventoryUI.RefreshPanel_UI();
    }

    public void SetItemSelected(GameObject currentItem)
    {
        _itemSelected = currentItem;
    }

    public void UpdateItem(ItemData itemName, int itemAmount)
    {
        if (itemName == null || itemAmount <= 0) return;

        if (_inventory.ContainsKey(itemName))
        {
            //Debug.Log("Cantidad antes: " + _inventory[itemName]);

            _inventory[itemName] -= itemAmount;

            //Debug.Log("Cantidad después: " + _inventory[itemName]);

            if (_inventory[itemName] <= 0)
            {
                _inventory.Remove(itemName);
            }
        }
    }

    //UTILIZACION DE ITEMS
    public Transform FindChild(Transform parent, string childName)
    {
        foreach (Transform child in parent)
        {
            if (child.name == childName) return child;

            Transform result = FindChild(child, childName);

            if (result != null) return result;
        }

        return null;
    }

    [ServerRpc]
    public void EquipItemServerRpc(string nameItem, ulong idPlayer, string nameAttribute, int upgradeValue)
    {
        foreach (var client in NetworkManager.Singleton.ConnectedClientsList)
        {
            if (client.ClientId == idPlayer)
            {
                EquipItemClientRpc(idPlayer, nameItem);

                PlayerStats stats = client.PlayerObject != null
                    ? client.PlayerObject.GetComponent<PlayerStats>()
                    : _player.GetComponent<PlayerStats>();

                if (stats == null) stats = PlayerStats.Instance;

                if (stats != null)
                {
                    stats.UpgradeAttributes(nameAttribute, upgradeValue);
                }
            }
        }
    }

    [ClientRpc]
    public void EquipItemClientRpc(ulong idPlayer, string nameItem) 
    {
        foreach (var client in NetworkManager.Singleton.ConnectedClientsList)
        {
            if (client.ClientId == idPlayer)
            {
                Transform _transformPlayer = client.PlayerObject.GetComponent<Transform>();
                GameObject _gameObjectEquip = FindChild(_transformPlayer, nameItem).gameObject; //Tomamos el objeto en escena de la parte del cuerpo requerida.
                _gameObjectEquip.SetActive(true);
            }
        }
    }

    public void Equip(EquippableData itemRecived, string nameItem, NetworkObject PlayerNet)
    {
        if (itemRecived != null)
        {
            ulong newId = PlayerNet.OwnerClientId;

            EquipItemServerRpc(nameItem, newId, itemRecived.enhancedAttribute.ToString(), itemRecived.upgradeValue);
            UpdateItem(itemRecived, 1);
        }
    }

    public void DropItem()
    {
        if (_itemSelected == null) return;

            if (_itemSelected.GetComponent<SlotUI>() == null) return;

            _currentItemData = _itemSelected.GetComponent<SlotUI>()._itemData;

            if (_currentItemData == null) return;

        DropItemServerRpc(_currentItemData._itemPrefab.name);

            UpdateItem(_currentItemData, 1);
            _inventoryUI.RefreshPanel_UI();

         _itemSelected = null;
    }

    [ServerRpc]
    public void DropItemServerRpc(string itemId)
    {
        GameObject currentDropItem = GetItemPrefab(itemId);

        if(currentDropItem == null) return;
        Debug.Log("-----INSTANCIAMOS EL ITEM EN EL MUNDO-----");
        GameObject _itemDrop = Instantiate(currentDropItem, transform.position, Quaternion.identity);
        _itemDrop.GetComponent<NetworkObject>().Spawn();
    }

    public GameObject GetItemPrefab(string itemId) 
    {
        NetworkManager networkManager = NetworkManager.Singleton;
        foreach (var prefabList in networkManager.NetworkConfig.Prefabs.NetworkPrefabsLists)
        {
            foreach (var networkPrefab in prefabList.PrefabList)
            {
                if (networkPrefab.Prefab.name == itemId) 
                {
                    Debug.Log("Se retorno: "+networkPrefab.Prefab.name);
                    return networkPrefab.Prefab;
                }
            }
        }
        Debug.Log($"Se retorno: NULL");
        return null;
    }

}
