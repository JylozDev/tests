namespace Tripolygon.UModelerX.Runtime;

public class FaceNormalCommand : UMXModelerCommandBase
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass19_0
	{
		public FaceNormalCommand <>4__this; //Field offset: 0x10
		public Quaternion inDeltaRotation; //Field offset: 0x18

		public <>c__DisplayClass19_0() { }

		internal void <UpdateRotation>b__0(Tuple<Int32, Int32> range, ParallelLoopState loopState) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass20_0
	{
		public EdMesh edMesh; //Field offset: 0x10
		public FaceNormalCommand <>4__this; //Field offset: 0x18
		public EdLoopNormal[] loopNormals; //Field offset: 0x20

		public <>c__DisplayClass20_0() { }

		internal void <SetNormals>b__0(Tuple<Int32, Int32> range, ParallelLoopState loopState) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass25_0
	{
		public FaceNormalCommand <>4__this; //Field offset: 0x10
		public EdMesh edMesh; //Field offset: 0x18

		public <>c__DisplayClass25_0() { }

		internal void <BackupData>b__0(Tuple<Int32, Int32> range, ParallelLoopState loopState) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass26_0
	{
		public FaceNormalCommand <>4__this; //Field offset: 0x10
		public EdMesh edMesh; //Field offset: 0x18

		public <>c__DisplayClass26_0() { }

		internal void <OnExecute>b__0(Tuple<Int32, Int32> range, ParallelLoopState loopState) { }

	}

	[CompilerGenerated]
	[SerializeField]
	private EdMesh <EdMesh>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <LoopIDs>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private bool <SetNormal>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private EdLoopNormal[] <BackupNormals>k__BackingField; //Field offset: 0x70
	[SerializeField]
	public EdLoopNormal[] Normals; //Field offset: 0x78

	public EdLoopNormal[] BackupNormals
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public virtual EdBuildHint BuildHint
	{
		 get { } //Length: 3
	}

	public EdMesh EdMesh
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Int32[] LoopIDs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public bool SetNormal
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public FaceNormalCommand() { }

	public virtual void BackupData() { }

	[CompilerGenerated]
	public EdLoopNormal[] get_BackupNormals() { }

	public virtual EdBuildHint get_BuildHint() { }

	[CompilerGenerated]
	public EdMesh get_EdMesh() { }

	[CompilerGenerated]
	public Int32[] get_LoopIDs() { }

	[CompilerGenerated]
	public bool get_SetNormal() { }

	protected virtual EdMesh GetEdMesh() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	[CompilerGenerated]
	public void set_BackupNormals(EdLoopNormal[] value) { }

	[CompilerGenerated]
	protected void set_EdMesh(EdMesh value) { }

	[CompilerGenerated]
	public void set_LoopIDs(Int32[] value) { }

	[CompilerGenerated]
	public void set_SetNormal(bool value) { }

	private void SetNormals(EdLoopNormal[] loopNormals) { }

	protected void UpdateLoops() { }

	public void UpdateRotation(Quaternion inDeltaRotation) { }

}

