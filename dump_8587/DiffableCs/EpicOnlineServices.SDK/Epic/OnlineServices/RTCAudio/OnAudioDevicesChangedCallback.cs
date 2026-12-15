namespace Epic.OnlineServices.RTCAudio;

public sealed class OnAudioDevicesChangedCallback : MulticastDelegate
{

	public OnAudioDevicesChangedCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref AudioDevicesChangedCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref AudioDevicesChangedCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref AudioDevicesChangedCallbackInfo data) { }

}

