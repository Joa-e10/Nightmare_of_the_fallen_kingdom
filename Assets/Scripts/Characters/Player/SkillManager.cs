using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class SkillManager : MonoBehaviour
{
    [SerializeField] private List<SkillData> _listSkill = new List<SkillData>();
    [SerializeField] private PlayerInput _playerInput;
    [SerializeField] private Transform _originSkill;
    [SerializeField] private Animator _animator;
    private int _damageSkill;

    private bool inCooldownQ;
    private bool inCooldownE;
    private Player _player;

    private Camera _camera;
    private Vector3 _directionMouse;
    private void Start()
    {
        _camera = Camera.main;
        _player = GetComponent<Player>();
    }

    public void AddSkill(SkillData newSkill) 
    {
        _listSkill.Add(newSkill);
    }
    private void OnUseSkill1(InputValue input)
    {
        if (input.isPressed && inCooldownQ == false)
        {
            if (_listSkill[0] != null)
            {
                CheckSkill(_listSkill[0]);
                Debug.Log("A");
                _animator.SetTrigger("inSpecialAttack");
                inCooldownQ = true;
                StartCoroutine(CooldownQ(_listSkill[0].cooldown));
            }
            else 
            {
                Debug.Log("No hay habilidad asignada");
            }
        }
    }

    private void OnUseSkill2(InputValue input)
    {
        if (input.isPressed && inCooldownE == false)
        {
            if (_listSkill[1] != null)
            {
                CheckSkill(_listSkill[1]);
                _animator.SetTrigger("inSpecialAttack");
                Debug.Log("E");
                inCooldownE = true;
                StartCoroutine(CooldownE(_listSkill[1].cooldown));
            }
            else
            {
                Debug.Log("No hay habilidad asignada");
            }
        }
    }

    private IEnumerator CooldownQ(float timeCooldown)
    {
        if (inCooldownQ == true)
        {
            yield return new WaitForSeconds(timeCooldown);
            inCooldownQ = false;
        }
    }

    private IEnumerator CooldownE(float timeCooldown)
    {
        if (inCooldownE == true)
        {
            yield return new WaitForSeconds(timeCooldown);
            inCooldownE = false;
        }
    }

    private void CheckSkill(SkillData skillInSlot) 
    {
        if (skillInSlot.type == SkillData.TypeSkill.offensive)
        {
            OffensiveSkill comp = skillInSlot._skillObject.GetComponent<OffensiveSkill>();
            comp.setDirectionSkill(_directionMouse);
            comp.setPosition(transform);

            comp.ActivateAbility(_player);
        }
        else 
        {
            GameObject skillSpawn = Instantiate(skillInSlot._skillObject, _originSkill.position, Quaternion.identity);
            DefensiveSkill comp = skillSpawn.GetComponent<DefensiveSkill>();
            comp.SetComponentPlayer(_player);
            comp.ActivateAbility(_player);
        }
    }
    void Update()
    {
        Vector2 mouseScreenPosition = Mouse.current.position.ReadValue();
        Ray ray = Camera.main.ScreenPointToRay(mouseScreenPosition);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            Vector3 mouseWorldPoint = hit.point;

            _directionMouse = mouseWorldPoint - transform.position;
            _directionMouse.Normalize();
        }
    }
}
