namespace Models.References.VigilantNpc;

public class VigilantNpcStateDescription : EnumItem
{
	private static readonly Enum<VigilantNpcStateDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly VigilantNpcStateDescription <Idle>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly VigilantNpcStateDescription <Detect>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private static readonly VigilantNpcStateDescription <AlarmToCall>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private static readonly VigilantNpcStateDescription <AlarmToDetect>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private static readonly VigilantNpcStateDescription <Call>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private static readonly VigilantNpcStateDescription <HandsUp>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private static readonly VigilantNpcStateDescription <Dead>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly bool <IsInteractAvailable>k__BackingField; //Field offset: 0x20

	public static VigilantNpcStateDescription AlarmToCall
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static VigilantNpcStateDescription AlarmToDetect
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static VigilantNpcStateDescription Call
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static VigilantNpcStateDescription Dead
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static VigilantNpcStateDescription Detect
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static ReadOnlyEnum<VigilantNpcStateDescription> Enum
	{
		 get { } //Length: 78
	}

	public static VigilantNpcStateDescription HandsUp
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static VigilantNpcStateDescription Idle
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public bool IsInteractAvailable
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	private static VigilantNpcStateDescription() { }

	private VigilantNpcStateDescription(string id, bool isInteractAvailable) { }

	[CompilerGenerated]
	public static VigilantNpcStateDescription get_AlarmToCall() { }

	[CompilerGenerated]
	public static VigilantNpcStateDescription get_AlarmToDetect() { }

	[CompilerGenerated]
	public static VigilantNpcStateDescription get_Call() { }

	[CompilerGenerated]
	public static VigilantNpcStateDescription get_Dead() { }

	[CompilerGenerated]
	public static VigilantNpcStateDescription get_Detect() { }

	public static ReadOnlyEnum<VigilantNpcStateDescription> get_Enum() { }

	[CompilerGenerated]
	public static VigilantNpcStateDescription get_HandsUp() { }

	[CompilerGenerated]
	public static VigilantNpcStateDescription get_Idle() { }

	[CompilerGenerated]
	public bool get_IsInteractAvailable() { }

}

