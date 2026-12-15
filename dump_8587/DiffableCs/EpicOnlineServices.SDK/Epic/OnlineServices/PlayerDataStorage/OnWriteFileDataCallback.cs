namespace Epic.OnlineServices.PlayerDataStorage;

public sealed class OnWriteFileDataCallback : MulticastDelegate
{

	public OnWriteFileDataCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref WriteFileDataCallbackInfo data, out ArraySegment<Byte>& outDataBuffer, AsyncCallback callback, object object) { }

	public override WriteResult EndInvoke(ref WriteFileDataCallbackInfo data, out ArraySegment<Byte>& outDataBuffer, IAsyncResult result) { }

	public override WriteResult Invoke(ref WriteFileDataCallbackInfo data, out ArraySegment<Byte>& outDataBuffer) { }

}

