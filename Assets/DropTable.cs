using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ChestRarityWeights
{
    [Header("Rarity Weights")]
    public float common;
    public float uncommon;
    public float rare;
    public float epic;
    public float legendary;
}

public class DropTable : MonoBehaviour
{
    [Header("Chest Type Weights")]
    public float woodChest = 450;
    public float bronzeChest = 250;
    public float silverChest = 100;
    public float goldChest = 50;
    public float platinumChest = 1;

    [Header("Wood Chest")]
    public ChestRarityWeights woodChestWeights = new ChestRarityWeights();

    [Header("Bronze Chest")]
    public ChestRarityWeights bronzeChestWeights = new ChestRarityWeights();

    [Header("Silver Chest")]
    public ChestRarityWeights silverChestWeights = new ChestRarityWeights();

    [Header("Gold Chest")]
    public ChestRarityWeights goldChestWeights = new ChestRarityWeights();

    [Header("Platinum Chest")]
    public ChestRarityWeights platinumChestWeights = new ChestRarityWeights();

    private class Chest
    {
        public string name;
        public float weight;
        public ChestRarityWeights rarities;

        public Chest(string name, float weight, ChestRarityWeights rarities)
        {
            this.name = name;
            this.weight = weight;
            this.rarities = rarities;
        }
    }

    private List<Chest> chests = new List<Chest>();

    void Awake()
    {
        chests = new List<Chest>()
        {
            new Chest("Wood Chest", woodChest, woodChestWeights),
            new Chest("Bronze Chest", bronzeChest, bronzeChestWeights),
            new Chest("Silver Chest", silverChest, silverChestWeights),
            new Chest("Gold Chest", goldChest, goldChestWeights),
            new Chest("Platinum Chest", platinumChest, platinumChestWeights)
        };
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Chest chosenChest = GetWeightedRandomChest();
            string chosenPrize = GetWeightedRandomPrize(chosenChest);
            Debug.Log($"You opened a [{chosenChest.name}] and received: {chosenPrize}!");
        }
    }

    private Chest GetWeightedRandomChest()
    {
        float totalWeight = 0f;
        foreach (Chest chest in chests)
            totalWeight += chest.weight;

        float randomValue = Random.Range(0, totalWeight);
        float cumulative = 0f;

        foreach (Chest chest in chests)
        {
            cumulative += chest.weight;
            if (randomValue <= cumulative)
                return chest;
        }

        return chests[0];
    }

    private string GetWeightedRandomPrize(Chest chest)
    {
        var r = chest.rarities;

        float totalWeight = r.common + r.uncommon + r.rare + r.epic + r.legendary;
        float randomValue = Random.Range(0, totalWeight);
        float cumulative = 0f;

        cumulative += r.common;
        if (randomValue <= cumulative) return "Common";

        cumulative += r.uncommon;
        if (randomValue <= cumulative) return "Uncommon";

        cumulative += r.rare;
        if (randomValue <= cumulative) return "Rare";

        cumulative += r.epic;
        if (randomValue <= cumulative) return "Epic";

        return "Legendary";
    }
}