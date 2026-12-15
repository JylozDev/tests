namespace Models.References.Container;

public class UnlockStateDescription : EnumItem
{
	private static readonly Enum<UnlockStateDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly UnlockStateDescription <Locked>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly UnlockStateDescription <Unlocked>k__BackingField; //Field offset: 0x10

	public static ReadOnlyEnum<UnlockStateDescription> Enum
	{
		 get { } //Length: 78
	}

	public static UnlockStateDescription Locked
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static UnlockStateDescription Unlocked
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static UnlockStateDescription() { }

	private UnlockStateDescription(string id) { }

	public static ReadOnlyEnum<UnlockStateDescription> get_Enum() { }

	[CompilerGenerated]
	public static UnlockStateDescription get_Locked() { }

	[CompilerGenerated]
	public static UnlockStateDescription get_Unlocked() { }

}

