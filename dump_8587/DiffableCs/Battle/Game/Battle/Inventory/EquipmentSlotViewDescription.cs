namespace Game.Battle.Inventory;

public class EquipmentSlotViewDescription : IIdentified
{
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<EquipSlotDescription> <Identified>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <MiniTooltipTitle>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <MiniTooltipDescription>k__BackingField; //Field offset: 0x20

	public override string Id
	{
		 get { } //Length: 61
	}

	public private IdentifiedProperty<EquipSlotDescription> Identified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString MiniTooltipDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString MiniTooltipTitle
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public EquipmentSlotViewDescription() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<EquipSlotDescription> get_Identified() { }

	[CompilerGenerated]
	public LocalizedString get_MiniTooltipDescription() { }

	[CompilerGenerated]
	public LocalizedString get_MiniTooltipTitle() { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<EquipSlotDescription> value) { }

	[CompilerGenerated]
	private void set_MiniTooltipDescription(LocalizedString value) { }

	[CompilerGenerated]
	private void set_MiniTooltipTitle(LocalizedString value) { }

}

