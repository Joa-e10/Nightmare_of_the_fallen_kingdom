using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class LevelData
{
    public int levelNumber;
    public int requiredXP;
    public int skillPointsReward = 1;
}

[CreateAssetMenu(fileName = "LevelManager", menuName = "Stats/Level Manager")]
public class LevelManager : ScriptableObject
{
    [Header("Configuración de Niveles")]
    public List<LevelData> levels = new List<LevelData>();
}