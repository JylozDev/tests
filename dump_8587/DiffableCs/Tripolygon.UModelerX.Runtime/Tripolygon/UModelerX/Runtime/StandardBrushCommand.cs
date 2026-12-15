namespace Tripolygon.UModelerX.Runtime;

public class StandardBrushCommand : BrushCommand
{
	[SerializeField]
	private float intensity; //Field offset: 0x78
	private Vector3[] VertexMoveScaleNormal; //Field offset: 0x80
	private Dictionary<Int32, Vector3> backupVerteices; //Field offset: 0x88
	[CompilerGenerated]
	private bool <Inverse>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private Vector3 <Normal>k__BackingField; //Field offset: 0x94

	public bool Inverse
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public Vector3 Normal
	{
		[CompilerGenerated]
		 get { } //Length: 25
		[CompilerGenerated]
		 set { } //Length: 22
	}

	public StandardBrushCommand(float intensity) { }

	[CompilerGenerated]
	public bool get_Inverse() { }

	[CompilerGenerated]
	public Vector3 get_Normal() { }

	protected virtual bool ProcessBrush(EdMesh edMesh, Int32[] newVertices, Single[] newStrengths) { }

	[CompilerGenerated]
	public void set_Inverse(bool value) { }

	[CompilerGenerated]
	public void set_Normal(Vector3 value) { }

}

