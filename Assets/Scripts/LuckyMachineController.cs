using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class LuckyMachineController
{
    private readonly MonoBehaviour host;
    private VisualElement root;
    private Button spinButton;
    private Label resultLabel;
    private Label pointsLabel;
    // 可调节扣除积分数，方便调试
    private int spinCost = 10;
    private readonly List<VisualElement> rewardItems = new List<VisualElement>();
    private Coroutine spinRoutine;
    private readonly System.Random random = new System.Random();

    public void SetSpinCost(int cost) => spinCost = cost;

    public LuckyMachineController(MonoBehaviour host)
    {
        this.host = host;
    }

    public void Initialize(VisualElement luckyMachineRoot)
    {
        if (luckyMachineRoot == null || root != null)
        {
            return;
        }

        root = luckyMachineRoot;
        spinButton = root.Q<Button>("spinButton");
        resultLabel = root.Q<Label>("resultLabel");

        rewardItems.Clear();
        rewardItems.AddRange(root.Query<VisualElement>(className: "reward-item").ToList());

        if (spinButton != null)
        {
            spinButton.clicked += OnSpinClicked;
        }

        // Prefer the dedicated lucky-machine label if present; fall back to template label.
        pointsLabel = root.Q<Label>("pointsLabel", "lucky-points") ?? root.Q<Label>("pointsLabel");
        if (pointsLabel != null)
        {
            var gs = GameState.Instance;
            if (gs != null)
            {
                UpdatePointsLabel(gs.Points);
                gs.OnPointsChanged += UpdatePointsLabel;
            }
        }

        UpdateResultLabel("点击按钮开始抽奖");
    }

    public void StopSpinning()
    {
        if (spinRoutine != null)
        {
            host.StopCoroutine(spinRoutine);
            spinRoutine = null;
        }
        ClearActiveHighlight();
        if (spinButton != null)
        {
            spinButton.SetEnabled(true);
        }
    }


    private void OnSpinClicked()
    {
        if (spinRoutine != null || rewardItems.Count == 0)
        {
            return;
        }

        var gsInstance = GameState.Instance;
        if (gsInstance != null)
        {
            if (!gsInstance.TrySpendPoints(spinCost))
            {
                UpdateResultLabel("积分不足");
                return;
            }
        }

        spinRoutine = host.StartCoroutine(SpinRoutine());
    }

    private void UpdatePointsLabel(int newPoints)
    {
        if (pointsLabel != null)
        {
            pointsLabel.text = $"积分：{newPoints}";
        }
    }

    private IEnumerator SpinRoutine()
    {
        spinButton?.SetEnabled(false);
        UpdateResultLabel("抽奖中...");

        int count = rewardItems.Count;
        int targetIndex = random.Next(count);
        int rounds = random.Next(3, 6) * count; // full fast cycles before easing
        int totalSteps = rounds + targetIndex;

        const float startDelay = 0.05f;
        const float endDelay = 0.28f;

        for (int step = 0; step <= totalSteps; step++)
        {
            int idx = step % count;
            SetActiveIndex(idx);

            float t = (float)step / Mathf.Max(1, totalSteps);
            float easedT = t * t; // smoother slowdown
            float delay = Mathf.Lerp(startDelay, endDelay, easedT);
            yield return new WaitForSeconds(delay);
        }

        var rewardItem = rewardItems[targetIndex];
        string rewardId = rewardItem?.name ?? $"reward-{targetIndex}";

        string resultText = HandleReward(rewardId);
        UpdateResultLabel(resultText);

        Debug.Log($"LuckyMachine reward:  (id: {rewardId})");

        spinButton?.SetEnabled(true);
        spinRoutine = null;
    }

    private void SetActiveIndex(int index)
    {
        for (int i = 0; i < rewardItems.Count; i++)
        {
            if (i == index)
            {
                rewardItems[i].AddToClassList("active");
            }
            else
            {
                rewardItems[i].RemoveFromClassList("active");
            }
        }
    }

    private void ClearActiveHighlight()
    {
        foreach (var item in rewardItems)
        {
            item.RemoveFromClassList("active");
        }
    }



    private void UpdateResultLabel(string text)
    {
        if (resultLabel != null)
        {
            resultLabel.text = text;
        }
    }

    private string HandleReward(string rewardId)
    {
        switch (rewardId)
        {
            case "reward-0":
                GameState.Instance?.AddPoints(500);
                return "获得500积分";
            default:
                return $"获得：{rewardId}";
        }
    }
}
