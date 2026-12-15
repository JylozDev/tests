namespace Epic.OnlineServices.Lobby;

public sealed class OnRTCRoomConnectionChangedCallback : MulticastDelegate
{

	public OnRTCRoomConnectionChangedCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref RTCRoomConnectionChangedCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref RTCRoomConnectionChangedCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref RTCRoomConnectionChangedCallbackInfo data) { }

}

