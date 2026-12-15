namespace Epic.OnlineServices.PlayerDataStorage;

public sealed class PlayerDataStorageFileTransferRequest : Handle
{

	public PlayerDataStorageFileTransferRequest() { }

	public PlayerDataStorageFileTransferRequest(IntPtr innerHandle) { }

	public Result CancelRequest() { }

	public Result GetFilename(out Utf8String outStringBuffer) { }

	public Result GetFileRequestState() { }

	public void Release() { }

}

