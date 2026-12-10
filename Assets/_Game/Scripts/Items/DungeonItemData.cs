using Unity.Localization;
using UnityEngine;

[CreateAssetMenu(fileName = "Item_NewItem", menuName = "Game Data/Dungeon Item Data")]
public class DungeonItemData : ScriptableObject
{
    [Header("식별 및 다국어 이름 (Unity 6.7 내장 Localization)")]
    [SerializeField] private string itemId = "item_scrap";
    [SerializeField] private LocalizedString displayName;

    [Header("할당량 기여 가치")]
    [Min(0)]
    [SerializeField] private int quotaValue = 10;

    [Header("UI / 인벤토리 아이콘")]
    [SerializeField] private Sprite icon;

    [Header("바닥 드롭 / 월드 스프라이트")]
    [SerializeField] private Sprite worldSprite;

    public string ItemId => itemId;
    public LocalizedString DisplayName => displayName;
    public int QuotaValue => quotaValue;
    public Sprite Icon => icon;
    public Sprite WorldSprite => worldSprite != null ? worldSprite : icon;
}