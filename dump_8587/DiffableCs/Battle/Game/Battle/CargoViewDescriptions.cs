namespace Game.Battle;

public class CargoViewDescriptions : ViewDescriptions<CargoDescription, CargoViewDescription>
{
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <SellPrice>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private Event <TakeEvent>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private Event <DropEvent>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private Event <TrunkTakeEvent>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private long <TriggerMarkerTime>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private Sprite <CargoIcon>k__BackingField; //Field offset: 0x50
	[SerializeField]
	private AssetReference _cargoSlotPrefab; //Field offset: 0x58
	[CompilerGenerated]
	private PooledLoadedComponentContent<CargoSlotView> <CargoSlot>k__BackingField; //Field offset: 0x60

	public private Sprite CargoIcon
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PooledLoadedComponentContent<CargoSlotView> CargoSlot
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

	public private LocalizedString SellPrice
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event TakeEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private long TriggerMarkerTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private Event TrunkTakeEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CargoViewDescriptions() { }

	protected virtual void AfterDeserialize() { }

	[CompilerGenerated]
	public Sprite get_CargoIcon() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<CargoSlotView> get_CargoSlot() { }

	[CompilerGenerated]
	public Event get_DropEvent() { }

	[CompilerGenerated]
	public LocalizedString get_SellPrice() { }

	[CompilerGenerated]
	public Event get_TakeEvent() { }

	[CompilerGenerated]
	public long get_TriggerMarkerTime() { }

	[CompilerGenerated]
	public Event get_TrunkTakeEvent() { }

	[CompilerGenerated]
	private void set_CargoIcon(Sprite value) { }

	[CompilerGenerated]
	private void set_CargoSlot(PooledLoadedComponentContent<CargoSlotView> value) { }

	[CompilerGenerated]
	private void set_DropEvent(Event value) { }

	[CompilerGenerated]
	private void set_SellPrice(LocalizedString value) { }

	[CompilerGenerated]
	private void set_TakeEvent(Event value) { }

	[CompilerGenerated]
	private void set_TriggerMarkerTime(long value) { }

	[CompilerGenerated]
	private void set_TrunkTakeEvent(Event value) { }

}

