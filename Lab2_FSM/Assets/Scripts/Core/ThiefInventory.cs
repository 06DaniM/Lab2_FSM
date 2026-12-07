using UnityEngine;

public class ThiefInventory : MonoBehaviour
{
    public bool HasKey { get; private set; }
    public bool HasTool { get; private set; }
    public bool HasTreasure { get; private set; }

    public void Add(ItemType type)
    {
        switch (type)
        {
            case ItemType.Key: HasKey = true; break;
            case ItemType.Tool: HasTool = true; break;
            case ItemType.Treasure: HasTreasure = true; break;
        }
    }
}