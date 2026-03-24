
using UnityEngine;
using UnityEngine.UIElements;
public class BattleView : MonoBehaviour
{
    private VisualElement root;
    private VisualElement battleThumbRoot;
    private Image thumb;
    private Label charNameLabel;
    private Label hpLabel;
    private Label apLabel;
    private Label spLabel;
    private Button moveButton;

    public Character current;
    private Coroutine apLabelShakeCoroutine;

    void OnEnable()
    {
        root = GetComponent<UIDocument>().rootVisualElement;
        battleThumbRoot = root.Q<VisualElement>("battle-thumb");
        thumb = root.Q<Image>("battle-thumb-image");
        charNameLabel = root.Q<Label>("battle-thumb-name");
        hpLabel = root.Q<Label>("battle-thumb-hp");
        apLabel = root.Q<Label>("battle-thumb-ap");
        spLabel = root.Q<Label>("battle-thumb-sp");
        moveButton = root.Q<Button>("move-button");

        if (moveButton != null)
        {
            moveButton.clicked -= OnMoveClicked;
            moveButton.clicked += OnMoveClicked;
        }

        thumb.style.backgroundColor = Color.clear;
        SetStatsVisible(false);
    }

    private void OnDisable()
    {
        if (moveButton != null)
        {
            moveButton.clicked -= OnMoveClicked;
        }

        UIEffect.StopShake(this, apLabel, ref apLabelShakeCoroutine);
    }

    private void OnMoveClicked()
    {
        if (current == null)
        {
            return;
        }

        if (!current.CanMove())
        {
            UIEffect.RestartShake(this, apLabel, ref apLabelShakeCoroutine);
            return;
        }

        if (UIManager.Instance == null) return;
        UIManager.Instance.BeginMoveSelection();
    }

    public void bindCharacter(Character target)
    {
        if (current == target) return;
        if (current != null)
        {
            current.onDataChanged -= updateUI;
        }
        current = target;
        updateUI(target);
        target.onDataChanged += updateUI;
    }

    public void unbindCharacter()
    {
        if (current != null)
        {
            current.onDataChanged -= updateUI;
            current = null;
            updateUI(null);
        }
    }

    private void updateUI(Character c)
    {
        if (c != null)
        {
            Sprite sp = c.GetComponent<SpriteRenderer>().sprite;
            thumb.style.backgroundImage = new StyleBackground(sp);
            charNameLabel.text = c.displayName;

            hpLabel.text = FormatStat("hp", c.CurrentHP, c.MaxHP);
            apLabel.text = FormatStat("ap", c.CurrentAP, c.MaxAP);
            spLabel.text = FormatStat("sp", c.CurrentSP, c.MaxSP);
            SetStatsVisible(true);
        }
        else
        {
            thumb.style.backgroundImage = null;
            charNameLabel.text = string.Empty;
            SetStatsVisible(false);
        }
    }

    public void SetStatsVisible(bool visible)
    {
        float opacity = visible ? 1f : 0f;
        root.style.opacity = opacity;

    }

    private static string FormatStat(string prefix, int current, int max)
    {
        int safeMax = Mathf.Max(0, max);
        int safeCurrent = safeMax == 0 ? Mathf.Max(0, current) : Mathf.Clamp(current, 0, safeMax);
        return $"{prefix}:{safeCurrent}/{safeMax}";
    }
}
