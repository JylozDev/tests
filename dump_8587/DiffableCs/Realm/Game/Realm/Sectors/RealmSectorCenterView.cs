namespace Game.Realm.Sectors;

[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class RealmSectorCenterView : MonoBehaviour, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<SectorDescription> <InsideSector>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private MeshFilter <MeshFilter>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private Vector3 <MarkerWorldPosition>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private MeshRenderer <MeshRenderer>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private MeshRenderer <SelectionMeshRenderer>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private MeshRenderer <BurnedMeshRenderer>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private Mesh <OriginalMesh>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private List<Vector2Int> <WorldCoords>k__BackingField; //Field offset: 0x60
	private readonly HashSet<Vector2Int> _worldCoordsHash; //Field offset: 0x68
	private Nullable<Boolean> _selectionEnabled; //Field offset: 0x70
	private Mesh _copyMesh; //Field offset: 0x78

	public private MeshRenderer BurnedMeshRenderer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private IdentifiedProperty<SectorDescription> InsideSector
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Vector3 MarkerWorldPosition
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 16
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

	public private MeshRenderer SelectionMeshRenderer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private List<Vector2Int> WorldCoords
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public RealmSectorCenterView() { }

	public bool Contains(Vector2Int value) { }

	public void EnableSelection(bool enable) { }

	[CompilerGenerated]
	public MeshRenderer get_BurnedMeshRenderer() { }

	[CompilerGenerated]
	public IdentifiedProperty<SectorDescription> get_InsideSector() { }

	[CompilerGenerated]
	public Vector3 get_MarkerWorldPosition() { }

	[CompilerGenerated]
	public MeshFilter get_MeshFilter() { }

	[CompilerGenerated]
	public MeshRenderer get_MeshRenderer() { }

	[CompilerGenerated]
	public Mesh get_OriginalMesh() { }

	[CompilerGenerated]
	public MeshRenderer get_SelectionMeshRenderer() { }

	[CompilerGenerated]
	public List<Vector2Int> get_WorldCoords() { }

	private Mesh GetCopyMesh() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	private void OnDestroy() { }

	[CompilerGenerated]
	private void set_BurnedMeshRenderer(MeshRenderer value) { }

	[CompilerGenerated]
	private void set_InsideSector(IdentifiedProperty<SectorDescription> value) { }

	[CompilerGenerated]
	private void set_MarkerWorldPosition(Vector3 value) { }

	[CompilerGenerated]
	private void set_MeshFilter(MeshFilter value) { }

	[CompilerGenerated]
	private void set_MeshRenderer(MeshRenderer value) { }

	[CompilerGenerated]
	private void set_OriginalMesh(Mesh value) { }

	[CompilerGenerated]
	private void set_SelectionMeshRenderer(MeshRenderer value) { }

	[CompilerGenerated]
	private void set_WorldCoords(List<Vector2Int> value) { }

	public void SetBurned(bool burned, Color cellColor) { }

	public void SetCellsColors(Color color) { }

	public void UpdateCells(float edgeWidth, Color edgeColor) { }

	public void UpdateOutline(float outlineWidth, Color outlineColor) { }

}

