using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Player : characters
{
    private bool _slotsFull;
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
    [SerializeField] public int currentLevel = 1;
    [SerializeField] public int currentXP = 0;

    [Header("Animations")]
    [SerializeField] private Animator _animator;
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

    void Start()
    {
        _hud = GetComponent<Inventory>();
        _characterController = GetComponent<CharacterController>();
        _currentHealth = 100;
    }

    void OnEnable()
    {
        Inventory.OnInventory += SetItemSaved;
    }
    void OnDisable()
    {
        Inventory.OnInventory -= SetItemSaved;
    }

    public override void OnNetworkSpawn()
    {
        _backgroundInventory = GameObject.Find("BackgroundInventory").GetComponent<Image>();
       // _inventoryLimit = GameObject.Find("InventoryLimit").GetComponent<Transform>();
        _playerInput.enabled = IsOwner;
        _cam.SetActive(IsOwner);
        heightLimit = transform.position.y - 5f;
    }

    public override void OnNetworkDespawn() 
    {
        _playerInput.enabled = false;
    }

    //DESPAWN DISTANCE
    private void FallDamage(Vector3 actuallyDistance)
    {
        if (actuallyDistance.y < heightLimit)
        {
            _fallDamage = _fallDamage + 1;
            TakeDamage(_fallDamage);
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

    //RECOLECCION
    private void OnPickUp(InputValue inputValue) // Metodo para la recoleccion del item.
    {
        Debug.Log("Valor del input: " + inputValue);
        if (inputValue.isPressed && _currentItem != null)// Si el inputValue esta siendo presionado y si "_currentIten" es verdadero.
        {
            _hud.AddItem(_currentItemData, _currentItem.getItemQuantity());
            pickUpServerRpc();
        }
        else 
        {
            Debug.Log("No esta dejandose alzar");
        }

        
    }
    [ServerRpc]
    private void pickUpServerRpc()
    {
      _currentItem.collected(); //Llamamos al metodo "collected" del objeto con el que esta colisionando
    }

    public bool GetItemSaved()//Metodo GET para enviar el valor de "_inInventory"
    {
        return _inInventory;
    }

    public void SetItemSaved(bool newState)//Metodo SET para actualizar el estado de "_inInventory"
    {
       _inInventory = newState;
    }

    private void OnTriggerEnter(Collider other) //Metodo con el que verificamos la colision de entrada.
    {
        Item item = other.gameObject.GetComponent<Item>(); // Tomamos el componente "Item" del objeto colisionado, en caso de tenerlo.

        if (item != null) //Si "item" tiene un valor distinto de null.
        {
            _currentItem = item; //"_currentItem" va a ser igual a item.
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

    //MEJORA DE ATRIBUTOS
    public void UpgradeAttributes(string nameAttribute, int newValue) 
    {
        if (_attributes.ContainsKey(nameAttribute)) 
        {
            Debug.Log("Se actualizaron los valores");
            _attributes[nameAttribute] += newValue;
        }
    }
    public void BuffAttributes(string nameAttribute, int afterValue) 
    {
        if (!_isEndBuff)
        {
            StartCoroutine(BuffTime(nameAttribute, afterValue));
        }
        else 
        {
            if (_attributes.ContainsKey(nameAttribute))
            {
                _attributes[nameAttribute] -= afterValue;
                _isEndBuff = true;
            }
        }
    }

    private IEnumerator BuffTime(string nameAttribute, int afterValue)
    {
        yield return new WaitForSeconds(3f);
        Debug.Log("Pasaron los 3 seg de buff");
        _isEndBuff = true;
        BuffAttributes(nameAttribute,afterValue);
    }

    /// <summary>
    /// Llama a esta función cuando el jugador mata a un enemigo para sumarle XP.
    /// </summary>
    public void AddXP(int amount)
    {
        currentXP += amount;
        CheckLevelUp();
    }

    private void CheckLevelUp()
    {
        if (levelManager == null)
        {
            Debug.LogWarning("LevelManager no está asignado en el Inspector de " + gameObject.name);
            return;
        }

        LevelData nextLevel = levelManager.GetLevelData(currentLevel + 1);

        // Verifica si acumula suficiente XP para subir de nivel (soporta múltiples niveles seguidos)
        while (nextLevel != null && currentXP >= nextLevel.requiredXP)
        {
            currentLevel++;
            OnLevelUp();

            nextLevel = levelManager.GetLevelData(currentLevel + 1);
        }
    }

    private void OnLevelUp()
    {
        Debug.Log($"¡Felicidades! Subiste al nivel {currentLevel}");
        
    }

    protected override void Die()
    {
        if (_isDie)
        {
            OnDiePlayer?.Invoke();
        }
    }

    public void SetPositionRespawn(NetworkObject playerObject) 
    {
        playerObject.transform.position = _respawnPoint.position;
    }
    void Update()
    {
        foreach(KeyValuePair<string, int> attribute in _attributes) 
        {
            //Debug.Log("Atributos: "+attribute.Key+" Valor: "+attribute.Value);
        }

        FallDamage(transform.transform.position);
        Vector3 moveDirection = GetCameraRelativeDirection();

        RotateCharacter(moveDirection);
        moveDirection = ApplyGravity(moveDirection);
        MoveCharacter(moveDirection);

        _inMove = _input.magnitude > 0.1f;

        OnUpdateAnimations();
    }

}