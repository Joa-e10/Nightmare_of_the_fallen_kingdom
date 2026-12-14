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
    public LevelManager _levelManager;
    public int _previousLevel = 0;

    private int _completeObjective;
    private string _targetIdObjective;

    private void OnEnable()
    {
        QuestsManager.OnReturnObjectiveComplete += SetObjectiveCompleteUI;
    }

    private void OnDisable()
    {
        QuestsManager.OnReturnObjectiveComplete -= SetObjectiveCompleteUI;
    }
    private void RefreshHealthBar()
    {
        _healthBar.value = _player.getlives();
    }
    private void RefreshexpBar()
    {
       _level.text = _player.currentLevel.ToString();

        if (_player.currentLevel == _previousLevel)
        {
            _expBar.value = _player.currentXP;
        }
        else 
        {
            _previousLevel = _player.currentLevel;
            _expBar.value = 0;
        }
    }

    public override void RefreshPanel_UI()
    {
        TakeOwner();
        if (_player == null) 
        {
            _player = _playerObject.GetComponent<Player>();
            _questManager = _playerObject.GetComponent<QuestsManager>();
            //_levelManager = _playerObject.GetComponent<LevelManager>();
        }
        RefreshHealthBar();
        RefreshexpBar();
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

    void Update()
    {
        RefreshPanel_UI();
    }

    public override void ActivatedItems_UI()
    {
    }
}
