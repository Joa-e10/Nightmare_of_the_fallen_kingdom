using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Player : characters
{
    private bool _inInventory;
    public float heightLimit;
    private int _fallDamage = 2;
    //ATRIBUTOS
    private Dictionary<string, int> _attributes = new Dictionary<string, int>()
    {
        {"Attack", 15},
        {"Mana", 18},
        {"Defense", 6}
    };

    [SerializeField]private NetworkObject _playerNet;

    private QuestsManager _questManager;
    private Inventory _hud;
    private bool _inRange;
    public ItemData _currentItemData;
    public Item _currentItem;
    private Vector3 _move;
    [SerializeField] private PlayerInput _playerInput;
    public Transform _inventoryLimit;
    public Canvas _canvasManager;
    public Image _backgroundInventory;
    private bool _usingItem;
    private bool _isEndBuff;
    //WEAPONS
    private bool attacking;
    [SerializeField]private GameObject _weaponMelee;

    //Character controller
    [SerializeField] private GameObject _cam;
    private CharacterController _characterController;
    private Vector2 _input;
    private float _yVelocity;
    private float _gravity = -9.81f;

    //Level System
    [Header("Sistema de Niveles")]
    [SerializeField] private LevelManager levelManager;

    [Header("Animations")]
    [SerializeField]private Transform _respawnPoint;

    public static event Action OnDiePlayer;
    protected void SetAttacking()
    {
        attacking = false;
    }

    public Dictionary<string, int> GetAttributes() 
    {
        return _attributes;
    }

    public override void OnNetworkSpawn()
    {

        _hud = GetComponent<Inventory>();
        _questManager = GetComponent<QuestsManager>();
        _characterController = GetComponent<CharacterController>();

            Debug.Log("¿Soy Owner?: " + IsOwner);

            GameObject bgObj = GameObject.Find("BackgroundInventory");
            if (bgObj != null)
            {
                _backgroundInventory = bgObj.GetComponent<Image>();
            }

            if (_playerInput != null)
            {
                _playerInput.enabled = IsOwner;
            }

            if (_cam != null)
            {
                _cam.SetActive(IsOwner);
            }

            heightLimit = transform.position.y - 5f;

            if (_characterController == null)
            {
                _characterController = GetComponent<CharacterController>();
            }

        if (!IsOwner) return;
        _currentHealth.Value = 1000;
    }

    public override void OnNetworkDespawn() 
    {
        _playerInput.enabled = false;
    }

    //DESPAWN DISTANCE
    private void FallDamage(Vector3 actuallyDistance)
    {
        if (actuallyDistance.y < heightLimit && _currentHealth.Value > 0)
        {
            _fallDamage = 2;
            TakeDamage(_fallDamage, NetworkObject);
        }
    }

    private Vector3 GetCameraRelativeDirection()
    {
            Transform cam = Camera.main.transform;

            Vector3 camForward = cam.forward;
            Vector3 camRight = cam.right;

            camForward.y = 0;
            camRight.y = 0;

            camForward.Normalize();
            camRight.Normalize();

            return camRight * _input.x + camForward * _input.y;
    }

    private Vector3 ApplyGravity(Vector3 moveDirection)
    {
        if (_characterController.isGrounded && _yVelocity < 0)
        {
            _yVelocity = -2f;
        }

        _yVelocity += _gravity * Time.deltaTime;
        moveDirection.y = _yVelocity;

        return moveDirection;
    }
    private void RotateCharacter(Vector3 moveDirection)
    {
            if (moveDirection.magnitude <= 0.1f) return;

            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);

            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 10f * Time.deltaTime);
    }

    private void MoveCharacter(Vector3 moveDirection)
    {
            _characterController.Move(moveDirection * _speed * Time.deltaTime);
        
    }

    //MOVIMIENTO
    private void OnMove(InputValue inputValue)  // Utilizamos el metodo OnMove designado para la accion de mover.
    {
        _input = inputValue.Get<Vector2>();
    }

    public override void TakeDamage(int amount, NetworkObject playerObject) // Usamos este metodo en public para que pueda ser llamado y bajar vida.
    {
       if (!IsOwner) return;

       _currentHealth.Value -= amount; // Se resta el daño de la cantidad de vida actual.
       _isDamaged = true;

       if (_currentHealth.Value <= 0) // Cuando la vida menor o igual a cero morimos.
       {
           _isDie = true;
       }
    }

    //RECOLECCION
    private void OnPickUp(InputValue inputValue) // Metodo para la recoleccion del item.
    {
        if (!inputValue.isPressed || _currentItem == null)
            return;

        // Reiniciamos el estado de guardado.
        SetItemSaved(false);

        // Intentamos agregar el objeto al inventario.
        _hud.AddItem(
            _currentItemData,
            _currentItem.getItemQuantity()
        );

        // Comprobamos si se guardó correctamente.
        if (!GetItemSaved())
        {
            Debug.Log("No se pudo guardar el objeto.");
            return;
        }

        NetworkObject netObj = _currentItem.GetComponent<NetworkObject>();

        Debug.Log("=== ESTADO DEL ITEM AL RECOLECTAR ===");
        Debug.Log("Jugador es Host: " + IsServer);
        Debug.Log("Jugador es Owner: " + IsOwner);
        Debug.Log("Item: " + _currentItem.name);
        Debug.Log("NetworkObject existe: " + (netObj != null));

        if (netObj == null || !netObj.IsSpawned)
        {
            Debug.LogWarning("El objeto no está spawneado.");
            return;
        }

        Debug.Log("NetworkObjectId: " + netObj.NetworkObjectId);

        NetworkObjectReference itemReference =
            new NetworkObjectReference(netObj);

        pickUpServerRpc(itemReference);
    }
    [ServerRpc]
    private void pickUpServerRpc(NetworkObjectReference itemReference)
    {
        Debug.Log("=== PICKUP SERVER RPC RECIBIDO ===");

        if (!itemReference.TryGet(out NetworkObject itemNetworkObject)) return;

        Item item = itemNetworkObject.GetComponent<Item>();

        if (item == null) return;

        if (_questManager != null)
        {
            _questManager.UpdateObjectiveRpc(itemNetworkObject.tag);
        }

        item.CollectedOnServer();
    }

    public bool GetItemSaved()//Metodo GET para enviar el valor de "_inInventory"
    {
        return _inInventory;
    }

    public void SetItemSaved(bool newState)//Metodo SET para actualizar el estado de "_inInventory"
    {
       _inInventory = newState;
       // Debug.Log("EL ITEM SE ESTA GUARDANDO EN: " +_inInventory);
    }

    private void OnTriggerEnter(Collider other) //Metodo con el que verificamos la colision de entrada.
    {
        Item item = other.gameObject.GetComponent<Item>(); // Tomamos el componente "Item" del objeto colisionado, en caso de tenerlo.

        if (item != null) //Si "item" tiene un valor distinto de null.
        {
            _currentItem = item; //"_currentItem" va a ser igual a item.

            Debug.Log("=== ASIGNACIÓN DE CURRENT ITEM ===" +
                $"Objeto detectado: {other.name}" +
                $"Instance ID: {other.gameObject.GetInstanceID()}" +
                $"Objeto raíz: {other.transform.root.name}");

            _hud.SetCurrentPickUp(_currentItem);
            _currentItemData = _currentItem._itemData;
            _currentItem._player = this.GetComponent<Player>();
            _currentItem._playerInventory = this.GetComponent<Inventory>();
        }


    }

    private void OnTriggerExit(Collider other)
    {
        Item item = other.gameObject.GetComponent<Item>();

        if (item != null) //Si "item" tiene un valor distinto de null.
        {
            _hud.SetCurrentPickUp(null);
            item._player = null;
            item._playerInventory = null;
            _currentItem = null; //"_currentItem" va a ser igual a null.
            _currentItemData = null;
        }
    }

    public void SetUsingItem(bool state) 
    {
        _usingItem = state;
    }
    public bool GetUsingItem()
    {
       return _usingItem;
    }

    public void OnAttack(InputValue value) 
    {
        if (value.isPressed && attacking == false) 
        {
            attacking = true;
            _animator.SetTrigger("isAttacking");
        }
    }

    public void OnUpdateAnimations() 
    {
        _animator.SetBool("isMove", _inMove);
        _animator.SetBool("isDie", _isDie);
    }
    protected override void Die()
    {
        if (_isDie)
        {
            OnDiePlayer?.Invoke();
        }
    }

    public void SetRespawnPoint(Transform checkPoint) 
    {
        _respawnPoint = checkPoint;
    }

    public void SetPositionRespawn() 
    {
        if (!IsOwner) return;

        // Desactivamos temporalmente el controlador
        _characterController.enabled = false;

        // Cambiamos la posición del jugador
        transform.position = _respawnPoint.position;

        // Volvemos a activar el controlador
        _characterController.enabled = true;

    }
    void Update()
    {
        FallDamage(transform.transform.position);
        Vector3 moveDirection = GetCameraRelativeDirection();

        RotateCharacter(moveDirection);
        moveDirection = ApplyGravity(moveDirection);
        MoveCharacter(moveDirection);

        _inMove = _input.magnitude > 0.1f;

        OnUpdateAnimations();
    }
}