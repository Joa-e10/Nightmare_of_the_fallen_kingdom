using System;
using UnityEngine;

public class PlayerLevel : MonoBehaviour
{
    [Header("Estado Actual (Runtime)")]

    [SerializeField] private LevelManager _levelManager;
    public int currentLevel = 1;
    public int currentXP = 0;
    public int availableSkillPoints = 0;

    public static event Action<int> OnLevelUp;
    public static event Action<int, int> OnXPChanged;
    public static event Action<int> OnSkillPointsChanged;
    public static event Action OnBarUpdate;

    public void Initialize()
    {
        currentLevel = 1;
        currentXP = 0;
        availableSkillPoints = 0;
    }
    private void OnEnable()
    {
        Enemy.OnReturnExp += AddXP;
    }

    private void OnDisable()
    {
        Enemy.OnReturnExp -= AddXP;
    }

    public void AddXP(int amount)
    {
        currentXP += amount;

        LevelData nextLevelData = GetLevelData(currentLevel + 1);
        Debug.Log($"Tenemos el nextLevel: {nextLevelData}");
        while (nextLevelData != null && currentXP >= nextLevelData.requiredXP)
        {
            currentXP -= nextLevelData.requiredXP;
            LevelUp();
            nextLevelData = GetLevelData(currentLevel + 1);
            Debug.Log($"Tenemos el Level Actual/new: {nextLevelData}");
        }
        int required = nextLevelData != null ? nextLevelData.requiredXP : 0;
        OnXPChanged?.Invoke(currentXP, required);
        OnBarUpdate?.Invoke();
    }

    public void LevelUp()
    {
        currentLevel++;
        LevelData reachedLevelData = GetLevelData(currentLevel);
        //availableSkillPoints += pointsEarned;

        if (reachedLevelData == null)
        {
            Debug.Log("No existe este component");
        }

        int pointsEarned = reachedLevelData.skillPointsReward;

        OnLevelUp?.Invoke(currentLevel);
        OnSkillPointsChanged?.Invoke(pointsEarned);

        Debug.Log($"¡Felicidades! Subiste al nivel {currentLevel}");
        Debug.Log($"Obtuviste {pointsEarned} SP");
    }

    /*public void AddSkillPoints(int amount)
    {
        if (amount <= 0) return;

        availableSkillPoints += amount;
        OnSkillPointsChanged?.Invoke(availableSkillPoints);
    }*/

    public LevelData GetLevelData(int level)
    {
        int index = level - 1;
        if (index >= 0 && index < _levelManager.levels.Count)
        {
            return _levelManager.levels[index];
        }
        return null;
    }

    /*public void ConsumeSkillPoint()
    {
        if (availableSkillPoints > 0)
        {
            availableSkillPoints--;
            OnSkillPointsChanged?.Invoke(availableSkillPoints);
        }
    }*/
}
