namespace Epic.OnlineServices.Achievements;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnQueryDefinitionsCompleteCallbackInternal : MulticastDelegate
{

	public OnQueryDefinitionsCompleteCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref OnQueryDefinitionsCompleteCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref OnQueryDefinitionsCompleteCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref OnQueryDefinitionsCompleteCallbackInfoInternal data) { }

}

