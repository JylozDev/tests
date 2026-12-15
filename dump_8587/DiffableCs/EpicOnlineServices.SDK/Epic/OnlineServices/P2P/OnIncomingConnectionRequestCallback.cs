namespace Epic.OnlineServices.P2P;

public sealed class OnIncomingConnectionRequestCallback : MulticastDelegate
{

	public OnIncomingConnectionRequestCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref OnIncomingConnectionRequestInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref OnIncomingConnectionRequestInfo data, IAsyncResult result) { }

	public override void Invoke(ref OnIncomingConnectionRequestInfo data) { }

}

