namespace Game.Realm.Sectors;

public class RealmGridView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private RealmSelectionCellView <RealmSelectionCellView>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private RealmSelectionCellView <RealmHoverCellView>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private List<RealmCellsView> <RealmSectorViews>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private List<RealmDottedLineView> <RealmDottedLineViews>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private RealmBurnCellsView <BurnView>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private List<RealmAdditionalSelection> <AdditionalSelectionViews>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private Transform <AlwaysVisibleCanvas>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private List<RealmSectorRoadView> <Roads>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private float <RightOffsetNormalized>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private List<RealmLocationView> <RealmLocations>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private List<RealmSectorCenterView> <SectorCenterViews>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[HideInInspector]
	[SerializeField]
	private List<RealmWorldCell> <WorldCells>k__BackingField; //Field offset: 0x78
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"sectors", "locations"})]
	private readonly Dictionary<Vector2Int, ValueTuple`2<Int32[], Int32[]>> _worldZones; //Field offset: 0x80
	private readonly Dictionary<LocationDescription, RealmLocationView> _realmLocationViews; //Field offset: 0x88
	private readonly Dictionary<SectorDescription, RealmSectorCenterView> _sectorCenterLocationViews; //Field offset: 0x90
	private readonly Dictionary<SectorDescription, RealmCellsView> _realmSectorViewsByDescription; //Field offset: 0x98

	public private List<RealmAdditionalSelection> AdditionalSelectionViews
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Transform AlwaysVisibleCanvas
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private RealmBurnCellsView BurnView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private List<RealmDottedLineView> RealmDottedLineViews
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private RealmSelectionCellView RealmHoverCellView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private List<RealmLocationView> RealmLocations
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private List<RealmCellsView> RealmSectorViews
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private RealmSelectionCellView RealmSelectionCellView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private float RightOffsetNormalized
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private List<RealmSectorRoadView> Roads
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private List<RealmSectorCenterView> SectorCenterViews
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private ReadOnlyEnum<SectorDescription> SectorDescriptionsEnum
	{
		private get { } //Length: 71
	}

	public private List<RealmWorldCell> WorldCells
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public RealmGridView() { }

	[CompilerGenerated]
	public List<RealmAdditionalSelection> get_AdditionalSelectionViews() { }

	[CompilerGenerated]
	public Transform get_AlwaysVisibleCanvas() { }

	[CompilerGenerated]
	public RealmBurnCellsView get_BurnView() { }

	[CompilerGenerated]
	public List<RealmDottedLineView> get_RealmDottedLineViews() { }

	[CompilerGenerated]
	public RealmSelectionCellView get_RealmHoverCellView() { }

	[CompilerGenerated]
	public List<RealmLocationView> get_RealmLocations() { }

	[CompilerGenerated]
	public List<RealmCellsView> get_RealmSectorViews() { }

	[CompilerGenerated]
	public RealmSelectionCellView get_RealmSelectionCellView() { }

	[CompilerGenerated]
	public float get_RightOffsetNormalized() { }

	[CompilerGenerated]
	public List<RealmSectorRoadView> get_Roads() { }

	[CompilerGenerated]
	public List<RealmSectorCenterView> get_SectorCenterViews() { }

	private ReadOnlyEnum<SectorDescription> get_SectorDescriptionsEnum() { }

	[CompilerGenerated]
	public List<RealmWorldCell> get_WorldCells() { }

	public RealmLocationView GetLocation(LocationDescription description) { }

	public RealmSelection GetNearestCameraSector(RealmSelection prioryRealmSelection, Camera camera) { }

	public RealmCellsView GetSector(SectorDescription description) { }

	public RealmSectorCenterView GetSectorCenter(SectorDescription description) { }

	private void OnEnable() { }

	[CompilerGenerated]
	private void set_AdditionalSelectionViews(List<RealmAdditionalSelection> value) { }

	[CompilerGenerated]
	private void set_AlwaysVisibleCanvas(Transform value) { }

	[CompilerGenerated]
	private void set_BurnView(RealmBurnCellsView value) { }

	[CompilerGenerated]
	private void set_RealmDottedLineViews(List<RealmDottedLineView> value) { }

	[CompilerGenerated]
	private void set_RealmHoverCellView(RealmSelectionCellView value) { }

	[CompilerGenerated]
	private void set_RealmLocations(List<RealmLocationView> value) { }

	[CompilerGenerated]
	private void set_RealmSectorViews(List<RealmCellsView> value) { }

	[CompilerGenerated]
	private void set_RealmSelectionCellView(RealmSelectionCellView value) { }

	[CompilerGenerated]
	private void set_RightOffsetNormalized(float value) { }

	[CompilerGenerated]
	private void set_Roads(List<RealmSectorRoadView> value) { }

	[CompilerGenerated]
	private void set_SectorCenterViews(List<RealmSectorCenterView> value) { }

	[CompilerGenerated]
	private void set_WorldCells(List<RealmWorldCell> value) { }

	private bool TryGetBuilding(Vector2Int worldCoords, out SettlementBuildingDescription buildingDescription, out SectorDescription sectorDescription) { }

	private bool TryGetLocation(Vector2Int worldCoords, out LocationDescription sectorDescription) { }

	public bool TryGetSector(SectorDescription description, out RealmCellsView view) { }

	public bool TryGetSectorCenter(SectorDescription description, out RealmSectorCenterView view) { }

	private bool TryGetSectorCenter(Vector2Int worldCoords, out SectorDescription sectorDescription) { }

	public bool TryGetSelection(Vector2 screenPosition, Camera camera, out RealmSelection selection) { }

	private bool TryGetSettlement(Vector2Int worldCoords, out SectorDescription sectorDescription, out SettlementDescription settlementDescription) { }

}

