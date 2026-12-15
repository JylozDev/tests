namespace Game.Global.Chat;

public class ChatSourceSettings
{
	[CompilerGenerated]
	private readonly ChatMessageComposition <Composition>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly ChatMessageType <Type>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly bool <IsPrivate>k__BackingField; //Field offset: 0x18

	public ChatMessageComposition Composition
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public bool IsPrivate
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ChatMessageType Type
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public ChatSourceSettings(ChatMessageComposition composition, ChatMessageType type, bool isPrivate) { }

	[CompilerGenerated]
	public ChatMessageComposition get_Composition() { }

	[CompilerGenerated]
	public bool get_IsPrivate() { }

	[CompilerGenerated]
	public ChatMessageType get_Type() { }

	public bool HasFlag(ChatMessageComposition composition) { }

}

