using System;
using System.Reflection;
using UnityEngine;

public class Npc : MonoBehaviour
{
    [SerializeField] private QuestsData _assignedMission;
    private string _dialogueNpc;
    private bool _isMissionDelivered = false;

    public static event Action<string, bool> OnDisplayEnter;

    private void OnTriggerEnter(Collider other)
    {
        Player player = other.GetComponent<Player>();
        QuestsManager questManager = other.GetComponent<QuestsManager>();

        if (player != null) 
        {
            _dialogueNpc = _assignedMission.description;
            OnDisplayEnter?.Invoke(_dialogueNpc, true);

            questManager.setListQuest(_assignedMission, _isMissionDelivered);

            _isMissionDelivered = true;

        }
    }

    private void OnTriggerExit(Collider other)
    {
        Player player = other.GetComponent<Player>();

        if (player != null) 
        {
            OnDisplayEnter?.Invoke(_dialogueNpc, false);
        }
    }
}
