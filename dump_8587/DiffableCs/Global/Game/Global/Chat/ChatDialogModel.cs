namespace Game.Global.Chat;

public class ChatDialogModel : ScreenModel
{
	private readonly ChatsModel _chatsModel; //Field offset: 0x18
	public bool IsInputFieldFocused; //Field offset: 0x20
	public ChatTab SelectedTab; //Field offset: 0x28
	[CompilerGenerated]
	private readonly ChatContextModel <Context>k__BackingField; //Field offset: 0x30

	public ChatContextModel Context
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ChatChannelModel SelectedChannel
	{
		 get { } //Length: 375
	}

	public ChatDialogModel(ChatsModel chatsModel) { }

	public void Close() { }

	[CompilerGenerated]
	public ChatContextModel get_Context() { }

	public ChatChannelModel get_SelectedChannel() { }

	public void Open() { }

	public void OpenPrivate(long publicId) { }

}

