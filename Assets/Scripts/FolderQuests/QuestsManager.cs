using System;
using System.Collections.Generic;
using UnityEngine;

public class QuestsManager : MonoBehaviour
{
    [SerializeField] private SkillManager _skillManager;
    [SerializeField] private Inventory _inventory;

    private Dictionary<string, int> _objectiveActually = new Dictionary<string, int>();
    private bool _isComplete;
    int objectivesComplete = 0;

    public static event Action<QuestsData> OnMissionComplete;

    void OnEnable()
    {
        Item.OnReturnTragetId += confirmObjectives;
        QuestsManager.OnMissionComplete += CollectionOfRewards;
    }
    void OnDisable()
    {
        Item.OnReturnTragetId -= confirmObjectives;
        QuestsManager.OnMissionComplete -= CollectionOfRewards;
    }

    [SerializeField] private List<QuestsData> _playerQuests = new List<QuestsData>();
    public void confirmObjectives(string targetId)
    {
        QuestsData actuallyQuest = _playerQuests[0];

        foreach (Objective _objectiveQuest in actuallyQuest.ObjectivesQuests)
        {
            if (!_objectiveActually.ContainsKey(_objectiveQuest.TargetId))
            {
                _objectiveActually.Add(_objectiveQuest.TargetId, 0);
                //Debug.Log("Se registro un nuevo item");
            }

            if (targetId == _objectiveQuest.TargetId)
            {
                _objectiveActually[targetId]++;
               // Debug.Log("Se recolecto un item mas");

                foreach (KeyValuePair<string, int> targetObjective in _objectiveActually)
                {
                    if (targetId == targetObjective.Key) 
                    {
                        if (targetObjective.Value != _objectiveQuest.Amount)
                        {
                            Debug.Log("No coincioden los montos, por ende no vamos a seguir contandolo para la mision");
                        }
                        else
                        {
                            objectivesComplete++;
                            Debug.Log("Se completo un objetivo");
                        }
                    }
                }
            }
        }

        if (objectivesComplete >= _objectiveActually.Count) 
        {
            Debug.Log("Se completo la mision");
            _isComplete = true;

            //OnMissionComplete?.Invoke(actuallyQuest);
            CollectionOfRewards(actuallyQuest);
            _playerQuests.Remove(actuallyQuest);
            //CollectionOfRewards(actuallyQuest);

        }
    }

    public void CollectionOfRewards(QuestsData actuallyQuest) 
    {
        switch (actuallyQuest.rewardType) 
        {
            case QuestsData.rewards.skills:

                _skillManager.AddSkill(actuallyQuest.skillReward);

                break;

            case QuestsData.rewards.items:

                _inventory.AddItem(actuallyQuest.itemReward, actuallyQuest.amountReward);

                break;
        }
    }
    void Update()
    {
        Debug.Log("HAY " + _objectiveActually.Count + " DE OBJETIVOS y COMPLETADOS " + objectivesComplete);
        /*foreach(KeyValuePair<string, int> requisito in _objectiveActually) 
        {
            Debug.Log("Tenemos: "+requisito.Key+ " con: "+requisito.Value);
        }*/
    }
}
