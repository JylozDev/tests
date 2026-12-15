namespace Game.Battle.ItemType;

[CreateAssetMenu(fileName = "BeltItemTypeViewDescription", menuName = "ScriptableObjects/ViewDescription/ItemType/BeltItemTypeDescription")]
public class BeltItemTypeViewDescription : InventoryItemTypeViewDescription
{
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <SlotCount>k__BackingField; //Field offset: 0x38

	public private LocalizedString SlotCount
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

	public BeltItemTypeViewDescription() { }

	[CompilerGenerated]
	public LocalizedString get_SlotCount() { }

	public virtual InventoryItemType get_Type() { }

	[CompilerGenerated]
	private void set_SlotCount(LocalizedString value) { }

}

