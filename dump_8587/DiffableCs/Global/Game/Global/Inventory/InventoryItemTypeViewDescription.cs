namespace Game.Global.Inventory;

public abstract class InventoryItemTypeViewDescription : ScriptableObject
{
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Name>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private Event <DragEvent>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Event <DropEvent>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private int <DropSoundPriority>k__BackingField; //Field offset: 0x30

	public private Event DragEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event DropEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private int DropSoundPriority
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private LocalizedString Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public abstract InventoryItemType Type
	{
		 get { } //Length: 0
	}

	protected InventoryItemTypeViewDescription() { }

	[CompilerGenerated]
	public Event get_DragEvent() { }

	[CompilerGenerated]
	public Event get_DropEvent() { }

	[CompilerGenerated]
	public int get_DropSoundPriority() { }

	[CompilerGenerated]
	public LocalizedString get_Name() { }

	public abstract InventoryItemType get_Type() { }

	[CompilerGenerated]
	private void set_DragEvent(Event value) { }

	[CompilerGenerated]
	private void set_DropEvent(Event value) { }

	[CompilerGenerated]
	private void set_DropSoundPriority(int value) { }

	[CompilerGenerated]
	private void set_Name(LocalizedString value) { }

}

