namespace Game.Realm.Sectors;

[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class RealmCellsView : MonoBehaviour, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<SectorDescription> <Sector>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private MeshFilter <MeshFilter>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private MeshRenderer <MeshRenderer>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private MeshRenderer <SelectionMeshRenderer>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private Mesh <OriginalMesh>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private List<RealmCell> <Cells>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private List<RealmBuildingCell> <BuildingCells>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private RealmMapCanvas <DetailCanvas>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private GameObject <PopulationContainer>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private bool <IsBurned>k__BackingField; //Field offset: 0x68
	private readonly Dictionary<Vector2Int, RealmBuildingCell> _buildingsByWorldCoords; //Field offset: 0x70
	private readonly Dictionary<Vector2Int, RealmCell> _cellsByWorldCoords; //Field offset: 0x78
	private Material _copyMaterial; //Field offset: 0x80
	private Mesh _copyMesh; //Field offset: 0x88
	private Nullable<Boolean> _selectionEnabled; //Field offset: 0x90

	public private List<RealmBuildingCell> BuildingCells
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private List<RealmCell> Cells
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private RealmMapCanvas DetailCanvas
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private bool IsBurned
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private MeshFilter MeshFilter
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private MeshRenderer MeshRenderer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Mesh OriginalMesh
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private GameObject PopulationContainer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private IdentifiedProperty<SectorDescription> Sector
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private MeshRenderer SelectionMeshRenderer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public RealmCellsView() { }

	public void EnableSelection(bool enable) { }

	[CompilerGenerated]
	public List<RealmBuildingCell> get_BuildingCells() { }

	[CompilerGenerated]
	public List<RealmCell> get_Cells() { }

	[CompilerGenerated]
	public RealmMapCanvas get_DetailCanvas() { }

	[CompilerGenerated]
	public bool get_IsBurned() { }

	[CompilerGenerated]
	public MeshFilter get_MeshFilter() { }

	[CompilerGenerated]
	public MeshRenderer get_MeshRenderer() { }

	[CompilerGenerated]
	public Mesh get_OriginalMesh() { }

	[CompilerGenerated]
	public GameObject get_PopulationContainer() { }

	[CompilerGenerated]
	public IdentifiedProperty<SectorDescription> get_Sector() { }

	[CompilerGenerated]
	public MeshRenderer get_SelectionMeshRenderer() { }

	public RealmCell GetCell(SettlementDescription settlement) { }

	public Vector3 GetCellWorldPosition(SettlementDescription settlement) { }

	private Mesh GetCopyMesh() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	private void OnDestroy() { }

	[CompilerGenerated]
	private void set_BuildingCells(List<RealmBuildingCell> value) { }

	[CompilerGenerated]
	private void set_Cells(List<RealmCell> value) { }

	[CompilerGenerated]
	private void set_DetailCanvas(RealmMapCanvas value) { }

	[CompilerGenerated]
	private void set_IsBurned(bool value) { }

	[CompilerGenerated]
	private void set_MeshFilter(MeshFilter value) { }

	[CompilerGenerated]
	private void set_MeshRenderer(MeshRenderer value) { }

	[CompilerGenerated]
	private void set_OriginalMesh(Mesh value) { }

	[CompilerGenerated]
	private void set_PopulationContainer(GameObject value) { }

	[CompilerGenerated]
	private void set_Sector(IdentifiedProperty<SectorDescription> value) { }

	[CompilerGenerated]
	private void set_SelectionMeshRenderer(MeshRenderer value) { }

	public void SetCellsColors(RealmCellViewModel[] realmCellViewModels, Color buildingsColor) { }

	public bool TryGetBuilding(Vector2Int worldCoords, out RealmBuildingCell result) { }

	public bool TryGetCell(Vector2Int worldCoords, out RealmCell result) { }

	public void UpdateCells(float edgeWidth, Color edgeColor) { }

	public void UpdateOutline(float outlineWidth, Color outlineColor) { }

}

