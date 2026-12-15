namespace Tripolygon.UModelerX.Runtime;

public class FlattenBrushCommand : BrushCommand
{
	[CompilerGenerated]
	private Plane <Plane>k__BackingField; //Field offset: 0x78
	private Dictionary<Int32, Vector3> backupVerteices; //Field offset: 0x88

	public Plane Plane
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public FlattenBrushCommand() { }

	public FlattenBrushCommand(AnimationCurve fallOff) { }

	[CompilerGenerated]
	public Plane get_Plane() { }

	protected virtual bool ProcessBrush(EdMesh edMesh, Int32[] newVertices, Single[] newStrengths) { }

	[CompilerGenerated]
	public void set_Plane(Plane value) { }

}

