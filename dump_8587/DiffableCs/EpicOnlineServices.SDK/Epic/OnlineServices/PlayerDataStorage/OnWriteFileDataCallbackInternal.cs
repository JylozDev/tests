namespace Epic.OnlineServices.PlayerDataStorage;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnWriteFileDataCallbackInternal : MulticastDelegate
{

	public OnWriteFileDataCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref WriteFileDataCallbackInfoInternal data, IntPtr outDataBuffer, out uint outDataWritten, AsyncCallback callback, object object) { }

	public override WriteResult EndInvoke(ref WriteFileDataCallbackInfoInternal data, out uint outDataWritten, IAsyncResult result) { }

	public override WriteResult Invoke(ref WriteFileDataCallbackInfoInternal data, IntPtr outDataBuffer, out uint outDataWritten) { }

}

