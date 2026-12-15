namespace Game.Battle.Inventory;

public class EquipmentSlotSoundsViewDescription : IIdentified
{
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<EquipSlotDelayDescription> <Identified>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private Event <Equip>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private Event <Unequip>k__BackingField; //Field offset: 0x20

	public private Event Equip
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public override string Id
	{
		 get { } //Length: 61
	}

	public private IdentifiedProperty<EquipSlotDelayDescription> Identified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event Unequip
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public EquipmentSlotSoundsViewDescription() { }

	[CompilerGenerated]
	public Event get_Equip() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<EquipSlotDelayDescription> get_Identified() { }

	[CompilerGenerated]
	public Event get_Unequip() { }

	[CompilerGenerated]
	private void set_Equip(Event value) { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<EquipSlotDelayDescription> value) { }

	[CompilerGenerated]
	private void set_Unequip(Event value) { }

}

