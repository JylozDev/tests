namespace Models.References;

public class PingMarkTypeDescription : EnumItem
{
	private static readonly Enum<PingMarkTypeDescription> _enum; //Field offset: 0x0
	public static float MaxDistance; //Field offset: 0x8
	public static float MaxDistanceSqr; //Field offset: 0xC
	[CompilerGenerated]
	private static readonly PingMarkTypeDescription <Point>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private static readonly PingMarkTypeDescription <Loot>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private static readonly PingMarkTypeDescription <Car>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private static readonly PingMarkTypeDescription <CharacterFriend>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private static readonly PingMarkTypeDescription <CharacterEnemy>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private static readonly PingMarkTypeDescription <ObserverEnemy>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private static readonly PingMarkTypeDescription <Helicopter>k__BackingField; //Field offset: 0x40

	public static PingMarkTypeDescription Car
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static PingMarkTypeDescription CharacterEnemy
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static PingMarkTypeDescription CharacterFriend
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static ReadOnlyEnum<PingMarkTypeDescription> Enum
	{
		 get { } //Length: 78
	}

	public static PingMarkTypeDescription Helicopter
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static PingMarkTypeDescription Loot
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static PingMarkTypeDescription ObserverEnemy
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static PingMarkTypeDescription Point
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static PingMarkTypeDescription() { }

	private PingMarkTypeDescription(string id) { }

	[CompilerGenerated]
	public static PingMarkTypeDescription get_Car() { }

	[CompilerGenerated]
	public static PingMarkTypeDescription get_CharacterEnemy() { }

	[CompilerGenerated]
	public static PingMarkTypeDescription get_CharacterFriend() { }

	public static ReadOnlyEnum<PingMarkTypeDescription> get_Enum() { }

	[CompilerGenerated]
	public static PingMarkTypeDescription get_Helicopter() { }

	[CompilerGenerated]
	public static PingMarkTypeDescription get_Loot() { }

	[CompilerGenerated]
	public static PingMarkTypeDescription get_ObserverEnemy() { }

	[CompilerGenerated]
	public static PingMarkTypeDescription get_Point() { }

}

