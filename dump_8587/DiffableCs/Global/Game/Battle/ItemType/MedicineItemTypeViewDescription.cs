namespace Game.Battle.ItemType;

[CreateAssetMenu(fileName = "MedicineItemTypeViewDescription", menuName = "ScriptableObjects/ViewDescription/ItemType/MedicineItemTypeDescription")]
public class MedicineItemTypeViewDescription : InventoryItemTypeViewDescription
{
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <HealingAmount>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Regenerate>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Duration>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Seconds>k__BackingField; //Field offset: 0x50

	public private LocalizedString Duration
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString HealingAmount
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString Regenerate
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString Seconds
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

	public MedicineItemTypeViewDescription() { }

	[CompilerGenerated]
	public LocalizedString get_Duration() { }

	[CompilerGenerated]
	public LocalizedString get_HealingAmount() { }

	[CompilerGenerated]
	public LocalizedString get_Regenerate() { }

	[CompilerGenerated]
	public LocalizedString get_Seconds() { }

	public virtual InventoryItemType get_Type() { }

	[CompilerGenerated]
	private void set_Duration(LocalizedString value) { }

	[CompilerGenerated]
	private void set_HealingAmount(LocalizedString value) { }

	[CompilerGenerated]
	private void set_Regenerate(LocalizedString value) { }

	[CompilerGenerated]
	private void set_Seconds(LocalizedString value) { }

}

