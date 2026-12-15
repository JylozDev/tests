namespace Epic.OnlineServices.Connect;

public sealed class OnCreateUserCallback : MulticastDelegate
{

	public OnCreateUserCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref CreateUserCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref CreateUserCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref CreateUserCallbackInfo data) { }

}

