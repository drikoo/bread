using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
public class TitleController : MonoBehaviour
{
    private Button newGameBtn;
    private Button teamManageBtn;
    private Button quitBtn;
    private VisualElement mainTitle;
    private VisualElement stageSelect;
    private VisualElement teamManage;
    private VisualElement luckyMachine;
    private Button goToLuckyDrawBtn;

    private Button stageBackBtn;
    private Button teamBackBtn;
    private Button luckyBackBtn;
    private Label topbarTeamLabel;
    private Label topbarNewGameLabel;
    private Label luckyTitleLabel;
    private ScrollView teamListScroll;
    private bool teamListInitialized;
    private Label characterNameLabel;
    private Label characterJobLabel;
    private Label attrAPLabel;
    private Label attrHPLabel;
    private Label attrSPLabel;
    private Label attrAttackLabel;
    private Label attrAgileLabel;
    private Label attrDefenseLabel;
    private Label attrLuckLabel;
    private Character selectedCharacter;
    private VisualElement armorListContainer;
    private List<VisualElement> armorSlots = new List<VisualElement>();
    private Dictionary<Button, System.Action> armorSlotCloseHandlers = new Dictionary<Button, System.Action>();
    private ScrollView foodLabelInventory;
    private VisualTreeAsset foodLabelItemTemplate;
    private LuckyMachineController luckyMachineController;

    private void OnEnable()
    {
        var uiDocument = GetComponent<UIDocument>();
        var root = uiDocument.rootVisualElement;

        newGameBtn = root.Q<Button>("newGameBtn");
        teamManageBtn = root.Q<Button>("teamManageBtn");
        mainTitle = root.Q<VisualElement>("mainTitle");
        stageSelect = root.Q<VisualElement>("stageSelect");
        teamManage = root.Q<VisualElement>("team-manage");
        luckyMachine = root.Q<VisualElement>("luckyMachine");
        quitBtn = root.Q<Button>("quitBtn");
        goToLuckyDrawBtn = root.Q<Button>("goToLuckyDraw");
        var topbarNewGame = root.Q<TemplateContainer>("topbar-newGame");
        var topbarTeam = root.Q<TemplateContainer>("topbar-team");
        var topbarLucky = root.Q<TemplateContainer>("topbar-lucky");
        stageBackBtn = topbarNewGame?.Q<Button>("backBtn");
        teamBackBtn = topbarTeam?.Q<Button>("backBtn");
        luckyBackBtn = topbarLucky?.Q<Button>("backBtn");
        topbarTeamLabel = topbarTeam?.Q<Label>("title");
        topbarNewGameLabel = topbarNewGame?.Q<Label>("title");
        luckyTitleLabel = topbarLucky?.Q<Label>("title");
        teamListScroll = teamManage?.Q<ScrollView>(null, "sidebar-scroll");
        characterNameLabel = root.Q<Label>("characterName");
        characterJobLabel = root.Q<Label>("characterJob");
        attrAPLabel = root.Q<Label>("attrAP");
        attrHPLabel = root.Q<Label>("attrHP");
        attrSPLabel = root.Q<Label>("attrSP");
        attrAttackLabel = root.Q<Label>("attrAttack");
        attrAgileLabel = root.Q<Label>("attrAgile");
        attrDefenseLabel = root.Q<Label>("attrDefense");
        attrLuckLabel = root.Q<Label>("attrLuck");
        armorListContainer = root.Q<VisualElement>(null, "armor-list");
        foodLabelInventory = teamManage?.Q<ScrollView>(null, "food-label-inventory");
        foodLabelItemTemplate = Resources.Load<VisualTreeAsset>("UI/FoodLabelItem");
        if (foodLabelItemTemplate == null)
        {
            Debug.LogWarning("FoodLabelItem template not found at Resources/UI/FoodLabelItem.uxml");
        }
        UpdateFoodLabelInventory();
        if (armorListContainer != null)
        {
            armorSlots = armorListContainer.Query<VisualElement>(className: "armor-slot").ToList();
            SetupArmorSlotCloseHandlers();
        }
        var luckyRoot = root.Q<VisualElement>("lucky-machine");
        luckyMachineController = new LuckyMachineController(this);
        luckyMachineController.Initialize(luckyRoot);

        // 3. 注册点击事件
        newGameBtn.clicked += () =>
        {
            // 4. 设置 display 为 none
            // StyleKeyword.None 对应 CSS 的 display: none
            mainTitle.style.display = DisplayStyle.None;
            stageSelect.style.display = DisplayStyle.Flex;
            if (teamManage != null) teamManage.style.display = DisplayStyle.None;
            if (luckyMachine != null) luckyMachine.style.display = DisplayStyle.None;
            luckyMachineController?.StopSpinning();
            if (topbarNewGameLabel != null) topbarNewGameLabel.text = "连接到房间";
        };

        teamManageBtn.clicked += () =>
        {
            mainTitle.style.display = DisplayStyle.None;
            stageSelect.style.display = DisplayStyle.None;
            if (luckyMachine != null) luckyMachine.style.display = DisplayStyle.None;
            luckyMachineController?.StopSpinning();
            teamManage.style.display = DisplayStyle.Flex;
            if (topbarTeamLabel != null)
            {
                topbarTeamLabel.text = "队伍管理";
            }
            InitializeTeamManageList();
            GameState.Instance?.Save();
        };

        if (goToLuckyDrawBtn != null)
        {
            goToLuckyDrawBtn.clicked += ShowLuckyMachine;
        }

        if (stageBackBtn != null)
        {
            stageBackBtn.clicked += () =>
            {
                mainTitle.style.display = DisplayStyle.Flex;
                stageSelect.style.display = DisplayStyle.None;
                if (luckyMachine != null) luckyMachine.style.display = DisplayStyle.None;
                luckyMachineController?.StopSpinning();
            };
        }

        if (teamBackBtn != null)
        {
            teamBackBtn.clicked += () =>
            {
                mainTitle.style.display = DisplayStyle.Flex;
                teamManage.style.display = DisplayStyle.None;
                if (luckyMachine != null) luckyMachine.style.display = DisplayStyle.None;
                luckyMachineController?.StopSpinning();
            };
        }

        if (luckyBackBtn != null)
        {
            luckyBackBtn.clicked += () =>
            {
                luckyMachineController?.StopSpinning();
                if (luckyMachine != null) luckyMachine.style.display = DisplayStyle.None;
                if (teamManage != null) teamManage.style.display = DisplayStyle.Flex;
            };
        }

        quitBtn.clicked += () =>
        {
            // 1. 如果在 Unity 编辑器中运行
            #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
            #else
                // 2. 如果是在打包后的应用程序中运行
                Application.Quit();
            #endif
        };

        InitializeTeamManageList();

    }

    private void OnDisable()
    {
        if (selectedCharacter != null)
        {
            selectedCharacter.onDataChanged -= OnCharacterDataChanged;
        }
        luckyMachineController?.StopSpinning();
    }

    private void ShowLuckyMachine()
    {
        if (luckyMachine == null)
        {
            return;
        }

        if (mainTitle != null) mainTitle.style.display = DisplayStyle.None;
        if (stageSelect != null) stageSelect.style.display = DisplayStyle.None;
        if (teamManage != null) teamManage.style.display = DisplayStyle.None;
        luckyMachine.style.display = DisplayStyle.Flex;

        if (luckyTitleLabel != null)
        {
            luckyTitleLabel.text = "抽奖机";
        }

        luckyMachineController?.StopSpinning();
    }

    private void InitializeTeamManageList()
    {
        if (teamListInitialized)
        {
            return;
        }

        if (teamListScroll == null)
        {
            teamListScroll = teamManage?.Q<ScrollView>(null, "sidebar-scroll");
            if (teamListScroll == null)
            {
                Debug.LogWarning("TeamManage list ScrollView not found.");
                return;
            }
        }

        teamListScroll.contentContainer.Clear();

        var prefabs = Resources.LoadAll<GameObject>("Character");
        Character firstSelectable = null;
        foreach (var prefab in prefabs)
        {
            var character = prefab.GetComponent<Character>() ?? prefab.GetComponentInChildren<Character>(true);
            if (character == null)
            {
                Debug.LogWarning($"Character prefab missing Character component: {prefab.name}");
                continue;
            }
            if (character.displayName == "") continue;

            var spriteRenderer = prefab.GetComponentInChildren<SpriteRenderer>(true);
            var listItem = BuildTeamListItem(character, spriteRenderer);
            listItem.RegisterCallback<ClickEvent>(_ => OnSelectCharacter(character));
            teamListScroll.contentContainer.Add(listItem);

            if (firstSelectable == null)
            {
                firstSelectable = character;
            }
        }

        teamListInitialized = true;

        if (selectedCharacter == null && firstSelectable != null)
        {
            OnSelectCharacter(firstSelectable);
        }
    }

    private VisualElement BuildTeamListItem(Character character, SpriteRenderer spriteRenderer)
    {
        var item = new VisualElement();
        item.AddToClassList("member-list-item");

        var image = new Image { name = "team-image" };
        image.AddToClassList("member-image");
        if (spriteRenderer != null && spriteRenderer.sprite != null)
        {
            image.style.backgroundImage = new StyleBackground(spriteRenderer.sprite);
        }

        var nameLabel = new Label { name = "team-name", text = character.displayName };
        nameLabel.AddToClassList("member-name");

        item.Add(image);
        item.Add(nameLabel);
        return item;
    }

    private VisualElement BuildFoodLabelItem(FoodLabel data)
    {
        VisualElement item = foodLabelItemTemplate != null
            ? foodLabelItemTemplate.Instantiate()
            : CreateFallbackFoodLabelItem();

        var image = item.Q<Image>("foodLabelIcon") ?? item.Q<Image>(className: "food-label-icon");
        if (image != null)
        {
            image.style.backgroundImage = data != null && data.Icon != null
                ? new StyleBackground(data.Icon)
                : StyleKeyword.None;
        }

        var nameLabel = item.Q<Label>("foodLabelName") ?? item.Q<Label>(className: "food-label-name");
        if (nameLabel != null)
        {
            nameLabel.text = data?.DisplayName ?? string.Empty;
        }

        var descLabel = item.Q<Label>("foodLabelDesc") ?? item.Q<Label>(className: "food-label-desc");
        if (descLabel != null)
        {
            descLabel.text = data?.Description ?? string.Empty;
        }

        if (item != null)
        {
            item.userData = data;
            item.RegisterCallback<ClickEvent>(_ => OnFoodLabelClicked(item, data));
        }

        return item;
    }

    private VisualElement CreateFallbackFoodLabelItem()
    {
        var item = new VisualElement();
        item.AddToClassList("food-label-item");

        var image = new Image();
        image.AddToClassList("food-label-icon");
        item.Add(image);

        var nameLabel = new Label();
        nameLabel.AddToClassList("food-label-name");
        item.Add(nameLabel);

        var descLabel = new Label();
        descLabel.AddToClassList("food-label-desc");
        item.Add(descLabel);

        return item;
    }

    private void UpdateFoodLabelInventory()
    {
        if (foodLabelInventory == null)
        {
            return;
        }

        foodLabelInventory.contentContainer.Clear();

        var gs = GameState.Instance;
        var inventory = gs != null ? gs.FoodLabelInventory : null;
        if (inventory == null || inventory.Count == 0)
        {
            return;
        }

        foreach (var stack in inventory)
        {
            if (stack == null || stack.label == null) continue;
            var count = Mathf.Max(1, stack.count);
            for (int i = 0; i < count; i++)
            {
                foodLabelInventory.contentContainer.Add(BuildFoodLabelItem(stack.label));
            }
        }
    }

    private void OnFoodLabelClicked(VisualElement item, FoodLabel label)
    {
        if (selectedCharacter == null || label == null || item == null)
        {
            return;
        }

        if (selectedCharacter.TryAddLabel(label))
        {
            item.RemoveFromHierarchy();
            UpdateArmorSlots(selectedCharacter);
        }
    }

    private void OnSelectCharacter(Character character)
    {
        if (selectedCharacter != null)
        {
            selectedCharacter.onDataChanged -= OnCharacterDataChanged;
        }

        selectedCharacter = character;
        if (character == null) return;

        selectedCharacter.onDataChanged += OnCharacterDataChanged;

        if (characterNameLabel != null)
        {
            characterNameLabel.text = character.displayName;
        }

        if (characterJobLabel != null)
        {
            characterJobLabel.text = GetJobDisplayName(character);
        }

        UpdateArmorSlots(character);
        UpdateStatLabels(character);
    }

    private void UpdateStatLabels(Character character)
    {
        if (character == null) return;

        var stat = character.stat;
        var baseStat = character.rawStat;

        string FormatStat(int value, int delta)
        {
            if (delta == 0) return value.ToString();
            var sign = delta > 0 ? "+" : string.Empty;
            return $"{value}({sign}{delta})";
        }

        if (attrAPLabel != null) attrAPLabel.text = FormatStat(stat.maxAP, stat.maxAP - baseStat.maxAP);
        if (attrHPLabel != null) attrHPLabel.text = FormatStat(stat.maxHP, stat.maxHP - baseStat.maxHP);
        if (attrSPLabel != null) attrSPLabel.text = FormatStat(stat.maxSP, stat.maxSP - baseStat.maxSP);
        if (attrAttackLabel != null) attrAttackLabel.text = FormatStat(stat.attack, stat.attack - baseStat.attack);
        if (attrAgileLabel != null) attrAgileLabel.text = FormatStat(stat.agile, stat.agile - baseStat.agile);
        if (attrDefenseLabel != null) attrDefenseLabel.text = FormatStat(stat.defense, stat.defense - baseStat.defense);
        if (attrLuckLabel != null) attrLuckLabel.text = FormatStat(stat.luck, stat.luck - baseStat.luck);
    }

    private void OnCharacterDataChanged(Character character)
    {
        if (character == selectedCharacter)
        {
            UpdateArmorSlots(character);
            UpdateStatLabels(character);
        }
    }

    private void SetupArmorSlotCloseHandlers()
    {
        if (armorSlots == null || armorSlots.Count == 0) return;

        for (int i = 0; i < armorSlots.Count; i++)
        {
            var button = armorSlots[i].Q<Button>(null, "armor-slot-close");
            if (button == null) continue;

            if (armorSlotCloseHandlers.TryGetValue(button, out var prevHandler))
            {
                button.clicked -= prevHandler;
            }

            int capturedIndex = i;
            System.Action handler = () => RemoveArmorLabel(capturedIndex);
            button.clicked += handler;
            armorSlotCloseHandlers[button] = handler;
        }
    }

    private void RemoveArmorLabel(int index)
    {
        if (selectedCharacter == null) return;

        var removed = selectedCharacter.RemoveLabelAt(index);
        if (removed != null)
        {
            AddFoodLabelToInventory(removed);
            UpdateArmorSlots(selectedCharacter);
        }
    }

    private void UpdateArmorSlots(Character character)
    {
        if (armorListContainer == null)
        {
            return;
        }

        if (armorSlots == null || armorSlots.Count == 0)
        {
            armorSlots = armorListContainer.Query<VisualElement>(className: "armor-slot").ToList();
            SetupArmorSlotCloseHandlers();
        }

        var labels = character?.Labels;
        var labelCount = labels?.Count ?? 0;

        int usableSlots = Mathf.Min(armorSlots.Count, 4);

        for (int i = 0; i < armorSlots.Count; i++)
        {
            var slot = armorSlots[i];
            var nameLabel = slot.Q<Label>(null, "armor-slot-name");
            var image = slot.Q<Image>(null, "armor-slot-image");
            var closeBtn = slot.Q<Button>(null, "armor-slot-close");

            if (i < usableSlots && i < labelCount && labels != null && labels[i] != null)
            {
                var data = labels[i];
                if (nameLabel != null)
                {
                    nameLabel.text = data.DisplayName;
                    nameLabel.style.display = DisplayStyle.Flex;
                }
                if (image != null)
                {
                    image.style.backgroundImage = data.Icon != null
                        ? new StyleBackground(data.Icon)
                        : StyleKeyword.None;
                    image.style.backgroundColor = StyleKeyword.Null;
                }
                if (closeBtn != null) closeBtn.style.display = DisplayStyle.Flex;
                slot.style.display = DisplayStyle.Flex;
            }
            else if (i < usableSlots)
            {
                if (nameLabel != null)
                {
                    nameLabel.text = string.Empty;
                    nameLabel.style.display = DisplayStyle.None;
                }
                if (closeBtn != null)
                {
                    closeBtn.style.display = DisplayStyle.None;
                }
                if (image != null)
                {
                    image.style.backgroundImage = StyleKeyword.None;
                    image.style.backgroundColor = Color.white;
                }
                slot.style.display = DisplayStyle.Flex;
            }
            else
            {
                // Hide any extra slots beyond the first four
                slot.style.display = DisplayStyle.None;
            }
        }
    }

    private string GetJobDisplayName(Character character)
    {
        switch (character.CharacterJob)
        {
            case CharacterJob.Warrior:
                return "战士";
            case CharacterJob.Mage:
                return "法师";
            case CharacterJob.Assassin:
                return "刺客";
            case CharacterJob.Medic:
                return "医疗";
            default:
                return character.CharacterJob.ToString();
        }
    }

    private void AddFoodLabelToInventory(FoodLabel label)
    {
        if (foodLabelInventory == null || label == null)
        {
            return;
        }

        var item = BuildFoodLabelItem(label);
        foodLabelInventory.contentContainer.Add(item);
    }
}
