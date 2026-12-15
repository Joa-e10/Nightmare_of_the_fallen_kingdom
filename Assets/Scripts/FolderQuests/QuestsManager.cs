using System;
using System.Collections.Generic;
using UnityEngine;

public class QuestsManager : MonoBehaviour
{
    [SerializeField] private SkillManager _skillManager;
    [SerializeField] private Inventory _inventory;

    private Dictionary<string, int> _currentObjectives = new Dictionary<string, int>();
    private Dictionary<string, int> _currentObjectivesAuxiliar = new Dictionary<string, int>();
    public List<Objective> _objectivesActually = new List<Objective>();
    public List<QuestsData> _questsCompletes = new List<QuestsData>();
    // int objectivesComplete = 0;
    [SerializeField] private List<QuestsData> _playerQuests = new List<QuestsData>();
    public static event Action<QuestsData> OnMissionComplete;
    public static event Action<string, int> OnReturnObjectiveComplete;

    void OnEnable()
    {
        Item.OnReturnTragetId += SearchObjectives;
        characters.OnReturnCharacterTag += SearchObjectives;
        QuestsManager.OnMissionComplete += CollectionOfRewards;
    }
    void OnDisable()
    {
        Item.OnReturnTragetId -= SearchObjectives;
        characters.OnReturnCharacterTag -= SearchObjectives;
        QuestsManager.OnMissionComplete -= CollectionOfRewards;
    }

    public List<QuestsData> GetListQuest() 
    {
        return _playerQuests;
    }

    public void setListQuest(QuestsData questRecived, bool stateDelivered) 
    {
        if (!stateDelivered)
        {
            _playerQuests.Add(questRecived);
        }
    }

    public void SearchObjectives(string targetId) //Obtenemos el "targetId" del objeto recolectado
    {
        if (targetId == "Player") return;
        QuestsData completeQuest = null;

        foreach (QuestsData actuallyQuest in _playerQuests) //Recorremos todas las misiones pendientes
        {

            completeQuest = actuallyQuest;

            //Debug.Log("Buscamos objetivos actual");
            foreach (Objective _objectiveQuest in actuallyQuest.ObjectivesQuests) //Dentro de cada misiion recorremos sus objetivos para completarlas
            {
                if (!_currentObjectives.ContainsKey(_objectiveQuest.TargetId))
                {
                    _currentObjectivesAuxiliar.Add(_objectiveQuest.TargetId, 0);
                }
                AddCurrentObjectives();
                _currentObjectivesAuxiliar.Clear();

                if (_objectiveQuest.TargetId == targetId && _currentObjectives.ContainsKey(targetId))
                    {
                        _currentObjectives[targetId]++;
                        CheckMissionProgress(completeQuest);
                        Debug.Log($"Se le suma la cantidad a {targetId}. Cantidad: {_currentObjectives[targetId]}");

                    }
            }
        }
    }
    public void CheckMissionProgress(QuestsData actuallyQuest)
    {
        int objectivesComplete = 0;

        foreach (Objective objectivesQuest in actuallyQuest.ObjectivesQuests)
        {
            foreach (KeyValuePair<string, int> objectiveInProgress in _currentObjectives)
            {
                if (objectivesQuest.TargetId == objectiveInProgress.Key)
                {
                    Debug.Log($"{objectivesQuest.TargetId} coincide en la busqueda");

                    if (objectiveInProgress.Value >= objectivesQuest.Amount)
                    {
                        objectivesComplete++;
                        OnReturnObjectiveComplete?.Invoke(objectivesQuest.TargetId, objectivesComplete);
                        Debug.Log($"Se le suma la cantidad a los objetivos: {objectivesComplete}");
                    }
                    else
                    {
                        Debug.Log("No alcanza al valor para completarla");
                    }
                }
                else 
                {
                    Debug.Log($"{objectivesQuest.TargetId} NO coincide en la busqueda");
                }
            }
        }

        if (objectivesComplete == actuallyQuest.ObjectivesQuests.Count)
        {
            Debug.Log("Mision completa, ahora a eliminarla del manager");
            DeleteMission(actuallyQuest);
        }
    }

    public void AddCurrentObjectives() 
    {
        if (_currentObjectivesAuxiliar.Count != 0) 
        {
            foreach (KeyValuePair<string, int> objectiveAdd in _currentObjectivesAuxiliar) 
            {
                _currentObjectives.Add(objectiveAdd.Key, 0);
            }
        }
    }

    public void DeleteMission(QuestsData questComplete) 
    {
        if (questComplete == null) return;

          CollectionOfRewards(questComplete);
          _playerQuests.Remove(questComplete);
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
       //Debug.Log("HAY " + _objectiveActually.Count + " DE OBJETIVOS y COMPLETADOS " + objectivesComplete);
        /*foreach(KeyValuePair<string, int> requisito in _objectiveActually) 
        {
            Debug.Log("Tenemos: "+requisito.Key+ " con: "+requisito.Value);
        }*/
    }
}
