namespace Game.Battle.Markers;

public class GrenadeMarkerModel : IMarkerModel
{
	[CompilerGenerated]
	private Vector3 <Position>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <ForceRemove>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly bool <Loop>k__BackingField; //Field offset: 0x1D
	[CompilerGenerated]
	private readonly GrenadeDescription <GrenadeDescription>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private bool <IsFar>k__BackingField; //Field offset: 0x28

	public override bool ForceRemove
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public GrenadeDescription GrenadeDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsFar
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public override bool Loop
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override Marker Marker
	{
		 get { } //Length: 6
	}

	public override Vector3 Position
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public GrenadeMarkerModel(Vector3 position, GrenadeDescription grenadeDescription, bool isFar) { }

	[CompilerGenerated]
	public override bool get_ForceRemove() { }

	[CompilerGenerated]
	public GrenadeDescription get_GrenadeDescription() { }

	[CompilerGenerated]
	public bool get_IsFar() { }

	[CompilerGenerated]
	public override bool get_Loop() { }

	public override Marker get_Marker() { }

	[CompilerGenerated]
	public override Vector3 get_Position() { }

	[CompilerGenerated]
	public override void set_ForceRemove(bool value) { }

	[CompilerGenerated]
	public void set_IsFar(bool value) { }

	[CompilerGenerated]
	public void set_Position(Vector3 value) { }

}

