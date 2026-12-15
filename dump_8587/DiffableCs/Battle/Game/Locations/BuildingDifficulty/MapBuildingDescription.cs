namespace Game.Locations.BuildingDifficulty;

[CreateAssetMenu(fileName = "MapBuildingViewDescriptions", menuName = "ScriptableObjects/ViewDescription/MapBuildingViewDescriptions")]
public class MapBuildingDescription : ScriptableObject
{
	[CompilerGenerated]
	[FilterEnumField]
	[SerializeField]
	private MapMarkerType <MarkerType>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FilterEnumField]
	[SerializeField]
	private MapMarkerType <RaidedMarkerType>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	[FilterEnumField]
	[SerializeField]
	private Marker <UiRaidedMarkerType>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Title>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Description>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <SizeDescription>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private List<LocationActivity> <LocationActivities>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<InventoryItemDescription>[] <Rewards>k__BackingField; //Field offset: 0x48

	public private LocalizedString Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private List<LocationActivity> LocationActivities
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private MapMarkerType MarkerType
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private MapMarkerType RaidedMarkerType
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private IdentifiedProperty<InventoryItemDescription>[] Rewards
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString SizeDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString Title
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Marker UiRaidedMarkerType
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public MapBuildingDescription() { }

	[CompilerGenerated]
	public LocalizedString get_Description() { }

	[CompilerGenerated]
	public List<LocationActivity> get_LocationActivities() { }

	[CompilerGenerated]
	public MapMarkerType get_MarkerType() { }

	[CompilerGenerated]
	public MapMarkerType get_RaidedMarkerType() { }

	[CompilerGenerated]
	public IdentifiedProperty<InventoryItemDescription>[] get_Rewards() { }

	[CompilerGenerated]
	public LocalizedString get_SizeDescription() { }

	[CompilerGenerated]
	public LocalizedString get_Title() { }

	[CompilerGenerated]
	public Marker get_UiRaidedMarkerType() { }

	[CompilerGenerated]
	private void set_Description(LocalizedString value) { }

	[CompilerGenerated]
	private void set_LocationActivities(List<LocationActivity> value) { }

	[CompilerGenerated]
	private void set_MarkerType(MapMarkerType value) { }

	[CompilerGenerated]
	private void set_RaidedMarkerType(MapMarkerType value) { }

	[CompilerGenerated]
	private void set_Rewards(IdentifiedProperty<InventoryItemDescription>[] value) { }

	[CompilerGenerated]
	private void set_SizeDescription(LocalizedString value) { }

	[CompilerGenerated]
	private void set_Title(LocalizedString value) { }

	[CompilerGenerated]
	private void set_UiRaidedMarkerType(Marker value) { }

}

