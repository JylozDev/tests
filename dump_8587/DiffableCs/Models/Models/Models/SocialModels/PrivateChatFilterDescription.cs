namespace Models.Models.SocialModels;

public class PrivateChatFilterDescription : EnumItem
{
	private static readonly Enum<PrivateChatFilterDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly PrivateChatFilterDescription <All>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly PrivateChatFilterDescription <None>k__BackingField; //Field offset: 0x10

	public static PrivateChatFilterDescription All
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static ReadOnlyEnum<PrivateChatFilterDescription> Enum
	{
		 get { } //Length: 78
	}

	public static PrivateChatFilterDescription None
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static PrivateChatFilterDescription() { }

	private PrivateChatFilterDescription(string id) { }

	[CompilerGenerated]
	public static PrivateChatFilterDescription get_All() { }

	public static ReadOnlyEnum<PrivateChatFilterDescription> get_Enum() { }

	[CompilerGenerated]
	public static PrivateChatFilterDescription get_None() { }

}

