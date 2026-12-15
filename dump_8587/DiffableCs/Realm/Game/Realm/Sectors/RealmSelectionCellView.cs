namespace Game.Realm.Sectors;

public class RealmSelectionCellView : MonoBehaviour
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

	public RealmSelectionCellView() { }

	[CompilerGenerated]
	public MeshFilter get_MeshFilter() { }

	[CompilerGenerated]
	public MeshRenderer get_MeshRenderer() { }

	private void OnDestroy() { }

	[CompilerGenerated]
	private void set_MeshFilter(MeshFilter value) { }

	[CompilerGenerated]
	private void set_MeshRenderer(MeshRenderer value) { }

	public void SetPosition(Vector3 localPosition) { }

	public void UpdateCell(float outlineWidth, Color outlineColor) { }

}

