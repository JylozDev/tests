namespace Models.References.HideObject;

[BinarySerializable]
public class HideObjectDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly long <HideTime>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly long <CheckTime>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Vector3 <HideOutPosition>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Vector3 <HideInPosition>k__BackingField; //Field offset: 0x3C

	public long CheckTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Vector3 HideInPosition
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public Vector3 HideOutPosition
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public long HideTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HideObjectDescription(string id, int index, long hideTime, long checkTime, Vector3 hideOutPosition, Vector3 hideInPosition) { }

	[CompilerGenerated]
	public long get_CheckTime() { }

	[CompilerGenerated]
	public Vector3 get_HideInPosition() { }

	[CompilerGenerated]
	public Vector3 get_HideOutPosition() { }

	[CompilerGenerated]
	public long get_HideTime() { }

}

