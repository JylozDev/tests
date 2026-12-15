namespace Epic.OnlineServices.RTCAudio;

public sealed class OnAudioInputStateCallback : MulticastDelegate
{

	public OnAudioInputStateCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref AudioInputStateCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref AudioInputStateCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref AudioInputStateCallbackInfo data) { }

}

