using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class PanelHudUI : PanelUI
{
    private Player _player;

    [SerializeField] private Slider _healthBar;
    [SerializeField] private Slider _expBar;
    [SerializeField] private TextMeshProUGUI _level;
    [SerializeField] private Transform _questContainer;
    [SerializeField] private GameObject _questPrefab;
    public List<QuestsData> _listOfQuest = new List<QuestsData>();
    private QuestsManager _questManager;
    public PlayerLevel _levelManager;
    [SerializeField] private LevelManager _listOfLevels;
    public int _previousLevel = 0;

    private int _completeObjective;
    private string _targetIdObjective;

    [SerializeField] private GameObject _dialogueWindow;
    [SerializeField] private TextMeshProUGUI _dialogueWindowText;

    private void OnEnable()
    {
        QuestsManager.OnReturnObjectiveComplete += SetObjectiveCompleteUI;
        Npc.OnDisplayEnter += RefreshDialogueNpc;
        PlayerLevel.OnBarUpdate += RefreshexpBar;
    }

    private void OnDisable()
    {
        QuestsManager.OnReturnObjectiveComplete -= SetObjectiveCompleteUI;
        Npc.OnDisplayEnter -= RefreshDialogueNpc;
        PlayerLevel.OnBarUpdate -= RefreshexpBar;
    }
    private void RefreshHealthBar()
    {
        _healthBar.value = _player.getlives();
    }
    private void RefreshexpBar()
    {
        _level.text = _levelManager.currentLevel.ToString();

        foreach (LevelData level in _listOfLevels.levels) 
        {
            if (_levelManager.currentLevel == level.levelNumber)
            {
                _expBar.value = _levelManager.currentXP;
                _expBar.maxValue = _listOfLevels.levels[_levelManager.currentLevel].requiredXP;
            }
        }
    }

    public override void RefreshPanel_UI()
    {
        TakeOwner();
        if (_player == null)
        {
            _player = _playerObject.GetComponent<Player>();
            _questManager = _playerObject.GetComponent<QuestsManager>();
            _levelManager = _playerObject.GetComponent<PlayerLevel>();

            RefreshexpBar();
        }
            RefreshHealthBar();
        //RefreshexpBar();
        RefreshContainerQuest();
    }

    public void RefreshContainerQuest() 
    {
        _listOfQuest = _questManager.GetListQuest();
        foreach (Transform t in _questContainer)
        {
            Destroy(t.gameObject);
        }

        foreach (QuestsData quest in _listOfQuest)
        {
            GameObject _newSlot = Instantiate(_questPrefab, _questContainer);
            SlotQuest_UI slotQuest = _newSlot.GetComponent<SlotQuest_UI>();

            slotQuest._textTitle.text = quest.title;
            slotQuest._textamountRequired.text = quest.ObjectivesQuests.Count.ToString();

            foreach (Objective actuallyObjective in quest.ObjectivesQuests) 
            {
                if (_targetIdObjective != null) 
                {
                    if (actuallyObjective.TargetId == _targetIdObjective)
                    {
                        slotQuest._textamountActually.text = _completeObjective.ToString();
                    }
                }
            }
        }
    }

    public void SetObjectiveCompleteUI(string targetId, int quantity) 
    {
        _completeObjective = quantity;
        _targetIdObjective = targetId;
    }

    private void RefreshDialogueNpc(string dialogueActually, bool stateWindow) 
    {
        if (!_playerObject.IsOwner) return;
        if (stateWindow)
        {
            _dialogueWindow.SetActive(stateWindow);
            _dialogueWindowText.text = dialogueActually;
        }
        else
        {
            _dialogueWindow.SetActive(stateWindow);
            _dialogueWindowText.text = dialogueActually;
        }
    }

    void Update()
    {
        RefreshPanel_UI();
    }

    public override void ActivatedItems_UI()
    {
    }
}
