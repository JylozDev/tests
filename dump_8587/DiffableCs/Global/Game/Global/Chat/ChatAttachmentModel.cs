namespace Game.Global.Chat;

public class ChatAttachmentModel
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ChatAttachmentModel <.cctor>b__8_0() { }

		internal void <.cctor>b__8_1(ChatAttachmentModel a) { }

	}

	internal enum Type : int
	{
		User = 0,
	}

	public static readonly ObjectPool<ChatAttachmentModel> Pool; //Field offset: 0x0
	public Type AttachmentType; //Field offset: 0x10
	public long UserPublicId; //Field offset: 0x18
	public string UserClanTag; //Field offset: 0x20
	public string UserNickname; //Field offset: 0x28

	private static ChatAttachmentModel() { }

	public ChatAttachmentModel() { }

	private void Clear() { }

}

