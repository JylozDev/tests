namespace Epic.OnlineServices.RTCAudio;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnAudioBeforeRenderCallbackInternal : MulticastDelegate
{

	public OnAudioBeforeRenderCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref AudioBeforeRenderCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref AudioBeforeRenderCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref AudioBeforeRenderCallbackInfoInternal data) { }

}

