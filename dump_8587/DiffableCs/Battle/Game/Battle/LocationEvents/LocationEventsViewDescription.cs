namespace Game.Battle.LocationEvents;

[DefaultMember("Item")]
public class LocationEventsViewDescription : ScriptableObject, ISerializationCallbackReceiver
{
	[SerializeField]
	private AssetReference _takeCargoPrefab; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <TakeCargoDescription>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private PaletteColor <PrepareColor>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private PaletteColor <ActiveColor>k__BackingField; //Field offset: 0x30
	[SerializeField]
	private AssetReference _interacCargoPointPrefab; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private long <EndEventTimeDuration>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private LocationEventViewDescription[] <Events>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <NoRobberEventsMessage>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <GetRobberRoleMessage>k__BackingField; //Field offset: 0x58
	private readonly Dictionary<LocationEventDescription, LocationEventViewDescription> _events; //Field offset: 0x60
	[CompilerGenerated]
	private PooledLoadedComponentContent<CargoExchangerView> <TakeCargo>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private PooledLoadedComponentContent<CargoView> <InteractCargoPoint>k__BackingField; //Field offset: 0x70

	public private PaletteColor ActiveColor
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	[Tooltip("Время указанно в милисекундах(1сек = 1000мс)")]
	public private long EndEventTimeDuration
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public LocationEventViewDescription[] Events
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public LocalizedString GetRobberRoleMessage
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public private PooledLoadedComponentContent<CargoView> InteractCargoPoint
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public LocationEventViewDescription Item
	{
		 get { } //Length: 83
	}

	public LocalizedString NoRobberEventsMessage
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public private PaletteColor PrepareColor
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PooledLoadedComponentContent<CargoExchangerView> TakeCargo
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public LocalizedString TakeCargoDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public LocationEventsViewDescription() { }

	[CompilerGenerated]
	public PaletteColor get_ActiveColor() { }

	[CompilerGenerated]
	public long get_EndEventTimeDuration() { }

	[CompilerGenerated]
	public LocationEventViewDescription[] get_Events() { }

	[CompilerGenerated]
	public LocalizedString get_GetRobberRoleMessage() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<CargoView> get_InteractCargoPoint() { }

	public LocationEventViewDescription get_Item(LocationEventDescription eventDescription) { }

	[CompilerGenerated]
	public LocalizedString get_NoRobberEventsMessage() { }

	[CompilerGenerated]
	public PaletteColor get_PrepareColor() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<CargoExchangerView> get_TakeCargo() { }

	[CompilerGenerated]
	public LocalizedString get_TakeCargoDescription() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_ActiveColor(PaletteColor value) { }

	[CompilerGenerated]
	private void set_EndEventTimeDuration(long value) { }

	[CompilerGenerated]
	public void set_Events(LocationEventViewDescription[] value) { }

	[CompilerGenerated]
	public void set_GetRobberRoleMessage(LocalizedString value) { }

	[CompilerGenerated]
	private void set_InteractCargoPoint(PooledLoadedComponentContent<CargoView> value) { }

	[CompilerGenerated]
	public void set_NoRobberEventsMessage(LocalizedString value) { }

	[CompilerGenerated]
	private void set_PrepareColor(PaletteColor value) { }

	[CompilerGenerated]
	private void set_TakeCargo(PooledLoadedComponentContent<CargoExchangerView> value) { }

	[CompilerGenerated]
	public void set_TakeCargoDescription(LocalizedString value) { }

}

