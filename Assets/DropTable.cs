using System.Collections.Generic;
using UnityEngine;

public class DropTable : MonoBehaviour
{
    public class Prize
    {
        public string name;
        public float weight;

        public Prize(string name, float weight)
        {
            this.name = name;
            this.weight = weight;
        }
    }

    public class Chest
    {
        public string name;
        public float weight;
        public List<Prize> prizes;

        public Chest(string name, float weight, List<Prize> prizes)
        {
            this.name = name;
            this.weight = weight;
            this.prizes = prizes;
        }
    }

    private List<Chest> chests;

    void Start()
    {
        List<Prize> woodChest = new List<Prize>()
        {
            new Prize("Common", 62),
            new Prize("Uncommon", 20),
            new Prize("Rare", 12),
            new Prize("Epic", 3),
            new Prize("Legendary", 1)
        };

        List<Prize> bronzeChest = new List<Prize>()
        {
            new Prize("Common", 48),
            new Prize("Uncommon", 28),
            new Prize("Rare", 18),
            new Prize("Epic", 4),
            new Prize("Legendary", 1)
        };

        List<Prize> silverChest = new List<Prize>()
        {
            new Prize("Common", 26),
            new Prize("Uncommon", 38),
            new Prize("Rare", 30),
            new Prize("Epic", 3),
            new Prize("Legendary", 1)
        };

        List<Prize> goldChest = new List<Prize>()
        {
            new Prize("Common", 52),
            new Prize("Uncommon", 26),
            new Prize("Rare", 16),
            new Prize("Epic", 3),
            new Prize("Legendary", 5)
        };

        List<Prize> platnuimChest = new List<Prize>()
        {
            new Prize("Common", 8),
            new Prize("Uncommon", 15),
            new Prize("Rare", 16),
            new Prize("Epic", 25),
            new Prize("Legendary", 33)
        };

        chests = new List<Chest>()
        {
            new Chest("Wood Chest", 50, woodChest),
            new Chest("Bronze Chest", 25, bronzeChest),
            new Chest("Silver Chest", 15, silverChest),
            new Chest("Gold Chest", 8, goldChest),
            new Chest("Platnuim Chest", 2, platnuimChest)
        };
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Chest chosenChest = GetWeightedRandomChest();
            Prize chosenPrize = GetWeightedRandomPrize(chosenChest);
            Debug.Log($"You opened a [{chosenChest.name}] and received: {chosenPrize.name}!");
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

    private Prize GetWeightedRandomPrize(Chest chest)
    {
        float totalWeight = 0f;
        foreach (Prize prize in chest.prizes)
            totalWeight += prize.weight;

        float randomValue = Random.Range(0, totalWeight);
        float cumulative = 0f;

        foreach (Prize prize in chest.prizes)
        {
            cumulative += prize.weight;
            if (randomValue <= cumulative)
                return prize;
        }

        return chest.prizes[0];
    }
}

