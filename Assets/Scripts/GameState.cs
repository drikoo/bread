using System;
using System.IO;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using UnityEngine;

[DefaultExecutionOrder(-1000)]
public class GameState : MonoBehaviour
{
    public static GameState Instance { get; private set; }

    [DataContract]
    private class SaveData
    {
        [DataMember] public int points = 0;
        [DataMember] public FoodLabelInventoryData FoodLabelInventory = new FoodLabelInventoryData();
        [DataMember(Name = "Labels")] public Dictionary<string, List<string>> Labels = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
    }

    [DataContract]
    private class FoodLabelInventoryData
    {
        // Add new fields here to persist additional labels; field name must match prefab name
        [DataMember] public int 严选 = 0;
        [DataMember] public int 有机 = 0;
        [DataMember] public int defaultFoodLabel = 0;
    }

    [Serializable]
    public class FoodLabelStack
    {
        public FoodLabel label;
        public int count;
    }

    private string savePath;
    private int points;
    private readonly List<FoodLabelStack> foodLabelInventory = new List<FoodLabelStack>();
    public event Action<int> OnPointsChanged;
    public int Points => points;
    public IReadOnlyList<FoodLabelStack> FoodLabelInventory => foodLabelInventory;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        savePath = Path.Combine(Application.dataPath, "save.json");
        Load();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void EnsureExists()
    {
        if (Instance == null)
        {
            var go = new GameObject("GameState");
            go.hideFlags = HideFlags.HideAndDontSave;
            go.AddComponent<GameState>();
        }
    }

    private void Load()
    {
        try
        {
            if (File.Exists(savePath))
            {
                var json = File.ReadAllText(savePath);
                var sd = DeserializeSaveData(json);
                points = sd != null ? sd.points : 0;
                if (sd != null && sd.Labels == null)
                {
                    sd.Labels = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
                }

                foodLabelInventory.Clear();
                PopulateFoodLabelInventory(sd?.FoodLabelInventory);
                PopulateCharacterLabels(sd?.Labels);
            }
            else
            {
                points = 0;
                foodLabelInventory.Clear();
                Save();
            }
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"GameState Load failed: {ex}");
            points = 0;
            foodLabelInventory.Clear();
        }

        OnPointsChanged?.Invoke(points);
    }

    public void Save()
    {
        try
        {
            var sd = new SaveData { points = points };
            FillInventoryDataFromStacks(sd.FoodLabelInventory);
            FillCharacterLabels(sd.Labels);
            var json = SerializeSaveData(sd);
            File.WriteAllText(savePath, json);
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"GameState Save failed: {ex}");
        }
    }

    public bool TrySpendPoints(int amount)
    {
        if (amount <= 0) return true;
        if (points < amount) return false;
        points -= amount;
        Save();
        OnPointsChanged?.Invoke(points);
        return true;
    }

    public void AddPoints(int amount)
    {
        if (amount == 0) return;
        points += amount;
        Save();
        OnPointsChanged?.Invoke(points);
    }

    public void SetPoints(int value)
    {
        points = value;
        Save();
        OnPointsChanged?.Invoke(points);
    }

    /// <summary>
    /// Replace the current FoodLabelInventory with the given data and persist.
    /// </summary>
    public void SetFoodLabelInventory(Dictionary<string, int> inventory)
    {
        foodLabelInventory.Clear();
        PopulateFoodLabelInventory(inventory);
        Save();
    }

    private void PopulateFoodLabelInventory(FoodLabelInventoryData data)
    {
        if (data == null) return;

        var prefabMap = BuildPrefabMap();
        var fields = typeof(FoodLabelInventoryData).GetFields(BindingFlags.Public | BindingFlags.Instance);
        foreach (var field in fields)
        {
            if (field.FieldType != typeof(int)) continue;
            var count = (int)field.GetValue(data);
            if (count <= 0) continue;

            var name = field.Name;
            if (prefabMap.TryGetValue(name, out var label))
            {
                foodLabelInventory.Add(new FoodLabelStack { label = label, count = count });
            }
            else
            {
                Debug.LogWarning($"FoodLabel prefab not found for key '{name}' while loading inventory.");
            }
        }
    }

    private void PopulateFoodLabelInventory(Dictionary<string, int> inventory)
    {
        if (inventory == null || inventory.Count == 0)
        {
            return;
        }

        var prefabMap = BuildPrefabMap();
        foreach (var kvp in inventory)
        {
            if (kvp.Value <= 0) continue;
            if (prefabMap.TryGetValue(kvp.Key, out var label))
            {
                foodLabelInventory.Add(new FoodLabelStack { label = label, count = kvp.Value });
            }
            else
            {
                Debug.LogWarning($"FoodLabel prefab not found for key '{kvp.Key}' while loading inventory.");
            }
        }
    }

    private void PopulateCharacterLabels(Dictionary<string, List<string>> inventory)
    {
        if (inventory == null || inventory.Count == 0)
        {
            return;
        }

        var labelMap = BuildPrefabMap();
        var characterMap = BuildCharacterMap();

        foreach (var kvp in inventory)
        {
            if (!characterMap.TryGetValue(kvp.Key, out var character) || character == null)
            {
                Debug.LogWarning($"Character prefab not found for key '{kvp.Key}' while loading character inventory.");
                continue;
            }

            var targetList = character.labels ?? new List<FoodLabel>();
            targetList.Clear();

            var savedLabels = kvp.Value;
            if (savedLabels != null)
            {
                foreach (var labelName in savedLabels)
                {
                    if (string.IsNullOrWhiteSpace(labelName)) continue;
                    if (labelMap.TryGetValue(labelName, out var label))
                    {
                        targetList.Add(label);
                    }
                    else
                    {
                        Debug.LogWarning($"FoodLabel prefab not found for key '{labelName}' while loading character '{kvp.Key}'.");
                    }
                }
            }

            character.labels = targetList;
        }
    }

    private void FillCharacterLabels(Dictionary<string, List<string>> inventory)
    {
        if (inventory == null)
        {
            return;
        }

        inventory.Clear();
        var characterMap = BuildCharacterMap();

        foreach (var kvp in characterMap)
        {
            var labels = kvp.Value?.Labels;
            if (labels == null)
            {
                continue;
            }

            var labelNames = new List<string>();
            foreach (var label in labels)
            {
                if (label != null)
                {
                    labelNames.Add(label.gameObject.name);
                }
            }

            inventory[kvp.Key] = labelNames;
        }
    }

    private void FillInventoryDataFromStacks(FoodLabelInventoryData data)
    {
        if (data == null) return;

        // Reset all fields to zero before applying current stacks
        var fields = typeof(FoodLabelInventoryData).GetFields(BindingFlags.Public | BindingFlags.Instance);
        foreach (var field in fields)
        {
            if (field.FieldType == typeof(int))
            {
                field.SetValue(data, 0);
            }
        }

        foreach (var stack in foodLabelInventory)
        {
            if (stack?.label == null) continue;
            var name = stack.label.gameObject.name;
            var field = typeof(FoodLabelInventoryData).GetField(name, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
            if (field != null && field.FieldType == typeof(int))
            {
                field.SetValue(data, stack.count);
            }
            else
            {
                Debug.LogWarning($"Save failed: no field matches FoodLabel '{name}'. Add a field to FoodLabelInventoryData.");
            }
        }
    }

    private Dictionary<string, FoodLabel> BuildPrefabMap()
    {
        var map = new Dictionary<string, FoodLabel>(StringComparer.OrdinalIgnoreCase);
        var prefabs = Resources.LoadAll<GameObject>("FoodLabel");
        foreach (var prefab in prefabs)
        {
            if (prefab == null) continue;
            var label = prefab.GetComponent<FoodLabel>() ?? prefab.GetComponentInChildren<FoodLabel>(true);
            if (label != null)
            {
                map[prefab.name] = label;
            }
        }

        return map;
    }

    private Dictionary<string, Character> BuildCharacterMap()
    {
        var map = new Dictionary<string, Character>(StringComparer.OrdinalIgnoreCase);
        var prefabs = Resources.LoadAll<GameObject>("Character");
        foreach (var prefab in prefabs)
        {
            if (prefab == null) continue;
            var character = prefab.GetComponent<Character>() ?? prefab.GetComponentInChildren<Character>(true);
            if (character != null)
            {
                map[prefab.name] = character;
            }
        }

        return map;
    }

    private SaveData DeserializeSaveData(string json)
    {
        if (string.IsNullOrEmpty(json))
        {
            return new SaveData();
        }

        try
        {
            var serializer = new DataContractJsonSerializer(typeof(SaveData));
            using (var ms = new MemoryStream(Encoding.UTF8.GetBytes(json)))
            {
                return serializer.ReadObject(ms) as SaveData ?? new SaveData();
            }
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"Failed to deserialize save.json: {ex}");
            return new SaveData();
        }
    }

    private string SerializeSaveData(SaveData data)
    {
        if (data == null)
        {
            data = new SaveData();
        }

        try
        {
            var serializer = new DataContractJsonSerializer(typeof(SaveData));
            using (var ms = new MemoryStream())
            {
                serializer.WriteObject(ms, data);
                ms.Position = 0;
                using (var reader = new StreamReader(ms, Encoding.UTF8))
                {
                    return reader.ReadToEnd();
                }
            }
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"Failed to serialize save.json: {ex}");
            return "{}";
        }
    }
}
