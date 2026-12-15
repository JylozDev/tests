namespace Game.Battle.ItemType;

[CreateAssetMenu(fileName = "ArmorItemTypeViewDescription", menuName = "ScriptableObjects/ViewDescription/ItemType/ArmorItemTypeDescription")]
public class ArmorItemTypeViewDescription : InventoryItemTypeViewDescription
{
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Resistance>k__BackingField; //Field offset: 0x38

	public private LocalizedString Resistance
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

	public ArmorItemTypeViewDescription() { }

	[CompilerGenerated]
	public LocalizedString get_Resistance() { }

	public virtual InventoryItemType get_Type() { }

	[CompilerGenerated]
	private void set_Resistance(LocalizedString value) { }

}

