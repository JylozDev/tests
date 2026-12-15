namespace Epic.OnlineServices.RTCData;

public sealed class OnDataReceivedCallback : MulticastDelegate
{

	public OnDataReceivedCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref DataReceivedCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref DataReceivedCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref DataReceivedCallbackInfo data) { }

}

