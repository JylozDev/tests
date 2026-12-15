namespace Epic.OnlineServices.CustomInvites;

public sealed class OnCustomInviteRejectedCallback : MulticastDelegate
{

	public OnCustomInviteRejectedCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref CustomInviteRejectedCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref CustomInviteRejectedCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref CustomInviteRejectedCallbackInfo data) { }

}

