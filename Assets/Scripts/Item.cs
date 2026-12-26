using UnityEngine;

// Something the player can buy and sell.
// Make a new one in the Project window: right-click > Create > Ship Ship > Item.
[CreateAssetMenu(fileName = "NewItem", menuName = "Ship Ship/Item")]
public class Item : ScriptableObject
{
    [Tooltip("The name players see.")]
    [SerializeField] string displayName;
    [SerializeField] Sprite icon;

    public string DisplayName => displayName;
    public Sprite Icon => icon;
}
