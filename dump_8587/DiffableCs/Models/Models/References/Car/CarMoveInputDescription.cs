namespace Models.References.Car;

public class CarMoveInputDescription : EnumItem
{
	public const long CarDriverLookStateCooldown = 750; //Field offset: 0x0
	private static readonly Enum<CarMoveInputDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly CarMoveInputDescription <Forward>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly CarMoveInputDescription <Backward>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private static readonly CarMoveInputDescription <Neutral>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private static readonly CarMoveInputDescription <Burnout>k__BackingField; //Field offset: 0x20

	public static CarMoveInputDescription Backward
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static CarMoveInputDescription Burnout
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static ReadOnlyEnum<CarMoveInputDescription> Enum
	{
		 get { } //Length: 78
	}

	public static CarMoveInputDescription Forward
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static CarMoveInputDescription Neutral
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static CarMoveInputDescription() { }

	private CarMoveInputDescription(string id) { }

	[CompilerGenerated]
	public static CarMoveInputDescription get_Backward() { }

	[CompilerGenerated]
	public static CarMoveInputDescription get_Burnout() { }

	public static ReadOnlyEnum<CarMoveInputDescription> get_Enum() { }

	[CompilerGenerated]
	public static CarMoveInputDescription get_Forward() { }

	[CompilerGenerated]
	public static CarMoveInputDescription get_Neutral() { }

}

