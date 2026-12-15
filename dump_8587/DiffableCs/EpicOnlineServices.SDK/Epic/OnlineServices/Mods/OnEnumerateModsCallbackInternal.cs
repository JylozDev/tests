namespace Epic.OnlineServices.Mods;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnEnumerateModsCallbackInternal : MulticastDelegate
{

	public OnEnumerateModsCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref EnumerateModsCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref EnumerateModsCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref EnumerateModsCallbackInfoInternal data) { }

}

