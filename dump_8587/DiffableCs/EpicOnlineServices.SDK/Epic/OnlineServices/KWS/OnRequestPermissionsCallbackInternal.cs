namespace Epic.OnlineServices.KWS;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnRequestPermissionsCallbackInternal : MulticastDelegate
{

	public OnRequestPermissionsCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref RequestPermissionsCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref RequestPermissionsCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref RequestPermissionsCallbackInfoInternal data) { }

}

