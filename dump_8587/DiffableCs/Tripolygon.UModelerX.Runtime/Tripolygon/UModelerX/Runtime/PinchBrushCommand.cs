namespace Tripolygon.UModelerX.Runtime;

public class PinchBrushCommand : BrushCommand
{
	[CompilerGenerated]
	private Plane <Plane>k__BackingField; //Field offset: 0x78

	public Plane Plane
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public PinchBrushCommand() { }

	public PinchBrushCommand(AnimationCurve fallOff) { }

	[CompilerGenerated]
	public Plane get_Plane() { }

	protected virtual bool ProcessBrush(EdMesh edMesh, Int32[] newVertices, Single[] newStrengths) { }

	[CompilerGenerated]
	public void set_Plane(Plane value) { }

}

