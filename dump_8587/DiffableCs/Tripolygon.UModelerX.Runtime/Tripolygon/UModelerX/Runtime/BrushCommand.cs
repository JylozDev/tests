namespace Tripolygon.UModelerX.Runtime;

public class BrushCommand : EdMeshShelfCommand, IEdMeshShelfExecutor
{
	[CompilerGenerated]
	private Int32[] <NewVertexIDs>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private Single[] <NewStrengths>k__BackingField; //Field offset: 0x70

	public virtual EdBuildHint BuildHint
	{
		 get { } //Length: 21
	}

	public Single[] NewStrengths
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Int32[] NewVertexIDs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public BrushCommand() { }

	public BrushCommand(Int32[] inNewVertexIDs, Single[] inNewStrength, AnimationCurve fallOff) { }

	public void Assign(Int32[] inNewVertexIDs, Single[] inNewStrength, AnimationCurve fallOff) { }

	public virtual EdBuildHint get_BuildHint() { }

	[CompilerGenerated]
	public Single[] get_NewStrengths() { }

	[CompilerGenerated]
	public Int32[] get_NewVertexIDs() { }

	protected override bool ProcessBrush(EdMesh edMesh, Int32[] newVertices, Single[] newStrengths) { }

	[CompilerGenerated]
	public void set_NewStrengths(Single[] value) { }

	[CompilerGenerated]
	public void set_NewVertexIDs(Int32[] value) { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.CreateElement() { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.InitailizeShelf() { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.KillElement() { }

	private override void Tripolygon.UModelerX.Runtime.IEdMeshShelfExecutor.ModifyElement() { }

	private void UpdateBrush() { }

}

