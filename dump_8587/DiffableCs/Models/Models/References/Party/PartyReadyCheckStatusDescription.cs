namespace Models.References.Party;

public class PartyReadyCheckStatusDescription : EnumItem
{
	private static readonly Enum<PartyReadyCheckStatusDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly PartyReadyCheckStatusDescription <Ready>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly PartyReadyCheckStatusDescription <NotReady>k__BackingField; //Field offset: 0x10

	public static ReadOnlyEnum<PartyReadyCheckStatusDescription> Enum
	{
		 get { } //Length: 78
	}

	public static PartyReadyCheckStatusDescription NotReady
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static PartyReadyCheckStatusDescription Ready
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static PartyReadyCheckStatusDescription() { }

	private PartyReadyCheckStatusDescription(string id) { }

	public static ReadOnlyEnum<PartyReadyCheckStatusDescription> get_Enum() { }

	[CompilerGenerated]
	public static PartyReadyCheckStatusDescription get_NotReady() { }

	[CompilerGenerated]
	public static PartyReadyCheckStatusDescription get_Ready() { }

}

