namespace Tripolygon.UModelerX.Runtime.OldDataPack;

public class DataStructureSourceMesh : ScriptableObject
{
	[SerializeField]
	private EdMesh edMesh; //Field offset: 0x18
	[SerializeField]
	private string sourceGUID; //Field offset: 0x20
	[FormerlySerializedAs("lastOperatedBuidVersion")]
	[SerializeField]
	private DataStructureEdBuildVersion lastOperatedBuildVersion; //Field offset: 0x28
	[SerializeField]
	private RenderableMesh renderableMesh; //Field offset: 0x30
	[SerializeField]
	private EdElemSelection elemSelection; //Field offset: 0x38
	public List<String> materialsPath; //Field offset: 0x40
	[SerializeField]
	private bool enableRiggingData; //Field offset: 0x48
	[SerializeField]
	private DataStructureRiggingData riggingData; //Field offset: 0x50
	[SerializeField]
	public List<Int32> SelectedIDs; //Field offset: 0x58
	[SerializeField]
	public int LastClickedID; //Field offset: 0x60
	[SerializeField]
	public List<Int32> ExpandedIDs; //Field offset: 0x68
	public List<TexturePaintData> texturepaintdata; //Field offset: 0x70

	public DataStructureSourceMesh() { }

	internal void Deserialize(SourceMesh sourceMesh) { }

}

