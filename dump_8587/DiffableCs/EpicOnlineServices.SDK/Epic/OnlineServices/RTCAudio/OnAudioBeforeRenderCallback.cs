namespace Epic.OnlineServices.RTCAudio;

public sealed class OnAudioBeforeRenderCallback : MulticastDelegate
{

	public OnAudioBeforeRenderCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref AudioBeforeRenderCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref AudioBeforeRenderCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref AudioBeforeRenderCallbackInfo data) { }

}

