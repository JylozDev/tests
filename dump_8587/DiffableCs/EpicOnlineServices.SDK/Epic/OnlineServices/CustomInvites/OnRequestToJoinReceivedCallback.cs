namespace Epic.OnlineServices.CustomInvites;

public sealed class OnRequestToJoinReceivedCallback : MulticastDelegate
{

	public OnRequestToJoinReceivedCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref RequestToJoinReceivedCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref RequestToJoinReceivedCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref RequestToJoinReceivedCallbackInfo data) { }

}

