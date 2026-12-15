namespace Game.Global.Chat;

public class ChatContextModel
{
	[CompilerGenerated]
	private bool <IsOpen>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private ChatContext <Context>k__BackingField; //Field offset: 0x18

	public private ChatContext Context
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 26
	}

	public private bool IsOpen
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public ChatContextModel() { }

	public void Close() { }

	[CompilerGenerated]
	public ChatContext get_Context() { }

	[CompilerGenerated]
	public bool get_IsOpen() { }

	public void Open(ChatContext context) { }

	[CompilerGenerated]
	private void set_Context(ChatContext value) { }

	[CompilerGenerated]
	private void set_IsOpen(bool value) { }

}

