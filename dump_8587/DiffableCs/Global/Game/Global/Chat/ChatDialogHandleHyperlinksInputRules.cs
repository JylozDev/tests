namespace Game.Global.Chat;

public class ChatDialogHandleHyperlinksInputRules
{
	private readonly PublicIdModel _publicIdModel; //Field offset: 0x10

	public ChatDialogHandleHyperlinksInputRules(PublicIdModel publicIdModel) { }

	private ChatContext BuildContext(ChatMessageModel msg, Type type, long publicId) { }

	public bool TryBuildContext(string link, ChatMessageModel message, out ChatContext context) { }

	private bool TryBuildContextFromAttachment(Type type, long publicId, ChatAttachmentModel attachment, out ChatContext context) { }

	private bool TryParseAttachmentType(string link, out Type type, out long publicId) { }

}

