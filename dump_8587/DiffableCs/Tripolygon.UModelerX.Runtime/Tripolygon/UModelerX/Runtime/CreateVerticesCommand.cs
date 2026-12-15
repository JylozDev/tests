namespace Tripolygon.UModelerX.Runtime;

public class CreateVerticesCommand : UMXModelerCommandBase
{
	[SerializeField]
	private Int32[] newVertexIDs; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private Vector3[] <Positions>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private Boolean[] <ValidationTable>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <NewVertexIDs>k__BackingField; //Field offset: 0x70

	public virtual EdBuildHint BuildHint
	{
		 get { } //Length: 3
	}

	public private Int32[] NewVertexIDs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public Vector3[] Positions
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Boolean[] ValidationTable
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public CreateVerticesCommand(Vector3[] inPositions, Boolean[] inValidationTable = null) { }

	public CreateVerticesCommand(List<Vector3> inPositions, List<Boolean> inValidationTable = null) { }

	public virtual EdBuildHint get_BuildHint() { }

	[CompilerGenerated]
	public Int32[] get_NewVertexIDs() { }

	[CompilerGenerated]
	public Vector3[] get_Positions() { }

	[CompilerGenerated]
	public Boolean[] get_ValidationTable() { }

	protected virtual EdMesh GetEdMesh() { }

	protected virtual void OnAfterDeserialize() { }

	protected virtual void OnBeforeSerialize() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	[CompilerGenerated]
	private void set_NewVertexIDs(Int32[] value) { }

	[CompilerGenerated]
	public void set_Positions(Vector3[] value) { }

	[CompilerGenerated]
	public void set_ValidationTable(Boolean[] value) { }

}

