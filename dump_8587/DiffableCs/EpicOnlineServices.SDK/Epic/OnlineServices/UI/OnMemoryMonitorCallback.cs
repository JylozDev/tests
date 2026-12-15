namespace Epic.OnlineServices.UI;

public sealed class OnMemoryMonitorCallback : MulticastDelegate
{

	public OnMemoryMonitorCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref MemoryMonitorCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref MemoryMonitorCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref MemoryMonitorCallbackInfo data) { }

}

