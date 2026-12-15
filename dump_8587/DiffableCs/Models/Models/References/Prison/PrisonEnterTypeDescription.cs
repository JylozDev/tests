namespace Models.References.Prison;

public class PrisonEnterTypeDescription : EnumItem
{
	private static readonly Enum<PrisonEnterTypeDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly PrisonEnterTypeDescription <BeforeRealmLifetimeEnded>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly PrisonEnterTypeDescription <AfterRealmLifetimeEnded>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <Years>k__BackingField; //Field offset: 0x20

	public static PrisonEnterTypeDescription AfterRealmLifetimeEnded
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static PrisonEnterTypeDescription BeforeRealmLifetimeEnded
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static ReadOnlyEnum<PrisonEnterTypeDescription> Enum
	{
		 get { } //Length: 78
	}

	public int Years
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	private static PrisonEnterTypeDescription() { }

	private PrisonEnterTypeDescription(string id, int years) { }

	[CompilerGenerated]
	public static PrisonEnterTypeDescription get_AfterRealmLifetimeEnded() { }

	[CompilerGenerated]
	public static PrisonEnterTypeDescription get_BeforeRealmLifetimeEnded() { }

	public static ReadOnlyEnum<PrisonEnterTypeDescription> get_Enum() { }

	[CompilerGenerated]
	public int get_Years() { }

}

