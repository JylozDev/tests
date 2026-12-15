namespace Epic.OnlineServices.Friends;

public sealed class OnFriendsUpdateCallback : MulticastDelegate
{

	public OnFriendsUpdateCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref OnFriendsUpdateInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref OnFriendsUpdateInfo data, IAsyncResult result) { }

	public override void Invoke(ref OnFriendsUpdateInfo data) { }

}

