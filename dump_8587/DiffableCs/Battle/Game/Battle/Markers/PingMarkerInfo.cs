namespace Game.Battle.Markers;

[IsReadOnly]
public struct PingMarkerInfo
{
	[CompilerGenerated]
	private readonly PingMarkTypeDescription <Description>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Transform <Position>k__BackingField; //Field offset: 0x8

	public PingMarkTypeDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public Transform Position
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PingMarkerInfo(PingMarkTypeDescription description, Transform position) { }

	[CompilerGenerated]
	public PingMarkTypeDescription get_Description() { }

	[CompilerGenerated]
	public Transform get_Position() { }

}

