using UnityEngine;

public enum ItemType { Key, Tool, Treasure }

public class Collectible : MonoBehaviour
{
    public ItemType type;

    [Tooltip("Only for the treasure: it cannot be taken until this door is open.")]
    public Door requiredDoor;

    public bool IsCollected { get; private set; }

    public bool CanBeCollected => !IsCollected && (requiredDoor == null || requiredDoor.IsOpen);

    public bool Collect(ThiefInventory inventory)
    {
        if (!CanBeCollected) return false;
        inventory.Add(type);
        IsCollected = true;
        gameObject.SetActive(false);
        return true;
    }
}