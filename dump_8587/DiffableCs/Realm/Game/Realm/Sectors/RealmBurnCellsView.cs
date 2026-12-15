namespace Game.Realm.Sectors;

[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class RealmBurnCellsView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private MeshFilter <MeshFilter>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private MeshRenderer <MeshRenderer>k__BackingField; //Field offset: 0x28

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

	public RealmBurnCellsView() { }

	[CompilerGenerated]
	public MeshFilter get_MeshFilter() { }

	[CompilerGenerated]
	public MeshRenderer get_MeshRenderer() { }

	private void OnDestroy() { }

	[CompilerGenerated]
	private void set_MeshFilter(MeshFilter value) { }

	[CompilerGenerated]
	private void set_MeshRenderer(MeshRenderer value) { }

	public void UpdateCells(float edgeWidth, Color edgeColor, Color cellsColor) { }

	public void UpdateOutline(float outlineWidth, Color outlineColor) { }

}

