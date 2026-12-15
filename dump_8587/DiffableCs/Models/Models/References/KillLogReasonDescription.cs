namespace Models.References;

public class KillLogReasonDescription : EnumItem
{
	private static readonly Enum<KillLogReasonDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly KillLogReasonDescription <Murdered>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly KillLogReasonDescription <KnockedOut>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private static readonly KillLogReasonDescription <Handcuffed>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private static readonly KillLogReasonDescription <Arrested>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private static readonly KillLogReasonDescription <KnockoutFinish>k__BackingField; //Field offset: 0x28

	public static KillLogReasonDescription Arrested
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static ReadOnlyEnum<KillLogReasonDescription> Enum
	{
		 get { } //Length: 78
	}

	public static KillLogReasonDescription Handcuffed
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static KillLogReasonDescription KnockedOut
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static KillLogReasonDescription KnockoutFinish
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static KillLogReasonDescription Murdered
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static KillLogReasonDescription() { }

	private KillLogReasonDescription(string id) { }

	[CompilerGenerated]
	public static KillLogReasonDescription get_Arrested() { }

	public static ReadOnlyEnum<KillLogReasonDescription> get_Enum() { }

	[CompilerGenerated]
	public static KillLogReasonDescription get_Handcuffed() { }

	[CompilerGenerated]
	public static KillLogReasonDescription get_KnockedOut() { }

	[CompilerGenerated]
	public static KillLogReasonDescription get_KnockoutFinish() { }

	[CompilerGenerated]
	public static KillLogReasonDescription get_Murdered() { }

}

