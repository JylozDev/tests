namespace Epic.OnlineServices.PlayerDataStorage;

public sealed class OnDuplicateFileCompleteCallback : MulticastDelegate
{

	public OnDuplicateFileCompleteCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref DuplicateFileCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref DuplicateFileCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref DuplicateFileCallbackInfo data) { }

}

