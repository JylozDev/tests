namespace Epic.OnlineServices.TitleStorage;

public sealed class TitleStorageFileTransferRequest : Handle
{

	public TitleStorageFileTransferRequest() { }

	public TitleStorageFileTransferRequest(IntPtr innerHandle) { }

	public Result CancelRequest() { }

	public Result GetFilename(out Utf8String outStringBuffer) { }

	public Result GetFileRequestState() { }

	public void Release() { }

}

