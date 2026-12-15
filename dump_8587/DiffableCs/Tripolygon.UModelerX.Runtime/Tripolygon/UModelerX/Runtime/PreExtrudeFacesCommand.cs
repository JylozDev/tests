namespace Tripolygon.UModelerX.Runtime;

public class PreExtrudeFacesCommand : UMXCompositeCommand
{
	public Dictionary<Int32, Int32> VertexRemakeMatch; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private bool <SelectFaces>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <FaceIDs>k__BackingField; //Field offset: 0x70

	public virtual EdBuildHint BuildHint
	{
		 get { } //Length: 3
	}

	public Int32[] FaceIDs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public bool SelectFaces
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public PreExtrudeFacesCommand(List<Int32> inFaceIDs, bool bInSelectFaces = true) { }

	public virtual void BackupData() { }

	protected virtual void ExecuteCommandsImpl() { }

	public virtual EdBuildHint get_BuildHint() { }

	[CompilerGenerated]
	public Int32[] get_FaceIDs() { }

	[CompilerGenerated]
	public bool get_SelectFaces() { }

	[CompilerGenerated]
	public void set_FaceIDs(Int32[] value) { }

	[CompilerGenerated]
	public void set_SelectFaces(bool value) { }

}

