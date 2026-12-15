namespace Epic.OnlineServices.Friends;

public sealed class OnQueryFriendsCallback : MulticastDelegate
{

	public OnQueryFriendsCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref QueryFriendsCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref QueryFriendsCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref QueryFriendsCallbackInfo data) { }

}

