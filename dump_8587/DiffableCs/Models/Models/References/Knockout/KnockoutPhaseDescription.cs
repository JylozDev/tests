namespace Models.References.Knockout;

public class KnockoutPhaseDescription : EnumItem
{
	private static readonly Enum<KnockoutPhaseDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly KnockoutPhaseDescription <KnockedOut>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly KnockoutPhaseDescription <DelayAfterRevive>k__BackingField; //Field offset: 0x10

	public static KnockoutPhaseDescription DelayAfterRevive
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static ReadOnlyEnum<KnockoutPhaseDescription> Enum
	{
		 get { } //Length: 78
	}

	public static KnockoutPhaseDescription KnockedOut
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static KnockoutPhaseDescription() { }

	private KnockoutPhaseDescription(string id) { }

	[CompilerGenerated]
	public static KnockoutPhaseDescription get_DelayAfterRevive() { }

	public static ReadOnlyEnum<KnockoutPhaseDescription> get_Enum() { }

	[CompilerGenerated]
	public static KnockoutPhaseDescription get_KnockedOut() { }

}

