namespace Epic.OnlineServices.Sessions;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class SessionSearchOnFindCallbackInternal : MulticastDelegate
{

	public SessionSearchOnFindCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref SessionSearchFindCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref SessionSearchFindCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref SessionSearchFindCallbackInfoInternal data) { }

}

