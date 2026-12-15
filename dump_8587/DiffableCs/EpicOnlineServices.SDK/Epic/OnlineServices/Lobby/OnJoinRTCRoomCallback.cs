namespace Epic.OnlineServices.Lobby;

public sealed class OnJoinRTCRoomCallback : MulticastDelegate
{

	public OnJoinRTCRoomCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref JoinRTCRoomCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref JoinRTCRoomCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref JoinRTCRoomCallbackInfo data) { }

}

