namespace Epic.OnlineServices.RTCAudio;

public sealed class OnAudioOutputStateCallback : MulticastDelegate
{

	public OnAudioOutputStateCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref AudioOutputStateCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref AudioOutputStateCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref AudioOutputStateCallbackInfo data) { }

}

