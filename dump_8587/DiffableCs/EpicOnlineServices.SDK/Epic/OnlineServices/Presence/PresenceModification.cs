namespace Epic.OnlineServices.Presence;

public sealed class PresenceModification : Handle
{

	public PresenceModification() { }

	public PresenceModification(IntPtr innerHandle) { }

	public Result DeleteData(ref PresenceModificationDeleteDataOptions options) { }

	public void Release() { }

	public Result SetData(ref PresenceModificationSetDataOptions options) { }

	public Result SetJoinInfo(ref PresenceModificationSetJoinInfoOptions options) { }

	public Result SetRawRichText(ref PresenceModificationSetRawRichTextOptions options) { }

	public Result SetStatus(ref PresenceModificationSetStatusOptions options) { }

	public Result SetTemplateData(ref PresenceModificationSetTemplateDataOptions options) { }

	public Result SetTemplateId(ref PresenceModificationSetTemplateIdOptions options) { }

}

