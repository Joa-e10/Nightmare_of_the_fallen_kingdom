using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Objective
{
    public int parentId;
    public string TargetId;
    public int Amount;
}
[CreateAssetMenu(fileName = "Quest", menuName = "Scriptable Objects/QuestsDataOf")]
public class QuestsData : ScriptableObject
{
    public int id;
    public string title;
    public string description;
    public enum typeOfObjective { hunting, collect, goalDestination};
    public typeOfObjective type;
    public List<Objective> ObjectivesQuests = new List<Objective>();
    public enum rewards {items, skills};
    public rewards rewardType;
    public SkillData skillReward;
    public ItemData itemReward;
    public int amountReward;
}
