namespace Epic.OnlineServices.RTCAudio;

public sealed class OnAudioBeforeSendCallback : MulticastDelegate
{

	public OnAudioBeforeSendCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref AudioBeforeSendCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref AudioBeforeSendCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref AudioBeforeSendCallbackInfo data) { }

}

