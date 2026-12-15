namespace Game.Global.Chat;

public class ChatMessageModel
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ChatMessageModel <.cctor>b__19_0() { }

		internal void <.cctor>b__19_1(ChatMessageModel msg) { }

	}

	public static readonly ObjectPool<ChatMessageModel> Pool; //Field offset: 0x0
	public string Message; //Field offset: 0x10
	public string AuthorClanTag; //Field offset: 0x18
	public string AuthorNickname; //Field offset: 0x20
	public UserColorType AuthorNicknameColorType; //Field offset: 0x28
	public long PublicId; //Field offset: 0x30
	public long ClientDrawTs; //Field offset: 0x38
	public long ServerReceiveTs; //Field offset: 0x40
	public ChatMessageType Type; //Field offset: 0x48
	public bool IsPrivate; //Field offset: 0x4C
	public ChatMessageComposition Composition; //Field offset: 0x50
	public ChatAttachmentModel Attachment0; //Field offset: 0x58
	public ChatAttachmentModel Attachment1; //Field offset: 0x60
	private int _refCount; //Field offset: 0x68

	private static ChatMessageModel() { }

	public ChatMessageModel() { }

	private void Clear() { }

	public void DecReference() { }

	public bool HasFlag(ChatMessageComposition composition) { }

	public void IncReference() { }

}

