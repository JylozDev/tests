namespace Game.Battle.ItemType;

[CreateAssetMenu(fileName = "ArmorPlateItemTypeViewDescription", menuName = "ScriptableObjects/ViewDescription/ItemType/ArmorPlateItemTypeViewDescription")]
public class ArmorPlateItemTypeViewDescription : InventoryItemTypeViewDescription
{
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <ArmorRestoreAmount>k__BackingField; //Field offset: 0x38

	public private LocalizedString ArmorRestoreAmount
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public virtual InventoryItemType Type
	{
		 get { } //Length: 3
	}

	public ArmorPlateItemTypeViewDescription() { }

	[CompilerGenerated]
	public LocalizedString get_ArmorRestoreAmount() { }

	public virtual InventoryItemType get_Type() { }

	[CompilerGenerated]
	private void set_ArmorRestoreAmount(LocalizedString value) { }

}

