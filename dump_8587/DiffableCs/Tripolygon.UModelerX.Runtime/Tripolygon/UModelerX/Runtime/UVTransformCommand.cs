namespace Tripolygon.UModelerX.Runtime;

public class UVTransformCommand : UVPositionCommand
{
	[CompilerGenerated]
	[SerializeField]
	private Vector2 <Pos>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private float <Rot>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private Vector2 <Scale>k__BackingField; //Field offset: 0x84
	[CompilerGenerated]
	[SerializeField]
	private Vector2 <PivotPos>k__BackingField; //Field offset: 0x8C
	[CompilerGenerated]
	[SerializeField]
	private float <WorldSnap>k__BackingField; //Field offset: 0x94
	[CompilerGenerated]
	[SerializeField]
	private float <IncreamentSnap>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[SerializeField]
	private Vector2 <PixelSize>k__BackingField; //Field offset: 0x9C
	[CompilerGenerated]
	[SerializeField]
	private bool <CenterPixel>k__BackingField; //Field offset: 0xA4

	public virtual EdBuildHint BuildHint
	{
		 get { } //Length: 3
	}

	public bool CenterPixel
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public float IncreamentSnap
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		 set { } //Length: 9
	}

	public Vector2 PivotPos
	{
		[CompilerGenerated]
		 get { } //Length: 25
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Vector2 PixelSize
	{
		[CompilerGenerated]
		 get { } //Length: 25
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Vector2 Pos
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public float Rot
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		 set { } //Length: 9
	}

	public Vector2 Scale
	{
		[CompilerGenerated]
		 get { } //Length: 25
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public float WorldSnap
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		 set { } //Length: 9
	}

	public UVTransformCommand(UModelerXEditableMesh modelerMesh, IEnumerable<Int32> inUVIDs, Vector2 inPivotPos) { }

	public UVTransformCommand(UModelerXEditableMesh modelerMesh, IEnumerable<Int32> inUVIDs, int uvChannel = -1) { }

	private UVTransformCommand() { }

	public UVTransformCommand(UModelerXEditableMesh modelerMesh, int inFaceID, int uvChannel) { }

	public virtual EdBuildHint get_BuildHint() { }

	[CompilerGenerated]
	public bool get_CenterPixel() { }

	[CompilerGenerated]
	public float get_IncreamentSnap() { }

	[CompilerGenerated]
	public Vector2 get_PivotPos() { }

	[CompilerGenerated]
	public Vector2 get_PixelSize() { }

	[CompilerGenerated]
	public Vector2 get_Pos() { }

	[CompilerGenerated]
	public float get_Rot() { }

	[CompilerGenerated]
	public Vector2 get_Scale() { }

	[CompilerGenerated]
	public float get_WorldSnap() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	[CompilerGenerated]
	public void set_CenterPixel(bool value) { }

	[CompilerGenerated]
	public void set_IncreamentSnap(float value) { }

	[CompilerGenerated]
	public void set_PivotPos(Vector2 value) { }

	[CompilerGenerated]
	public void set_PixelSize(Vector2 value) { }

	[CompilerGenerated]
	public void set_Pos(Vector2 value) { }

	[CompilerGenerated]
	public void set_Rot(float value) { }

	[CompilerGenerated]
	public void set_Scale(Vector2 value) { }

	[CompilerGenerated]
	public void set_WorldSnap(float value) { }

	public void UpdatePosition(bool isRedoing) { }

}

