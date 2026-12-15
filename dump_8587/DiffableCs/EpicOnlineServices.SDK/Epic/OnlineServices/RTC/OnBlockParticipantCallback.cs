namespace Epic.OnlineServices.RTC;

public sealed class OnBlockParticipantCallback : MulticastDelegate
{

	public OnBlockParticipantCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref BlockParticipantCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref BlockParticipantCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref BlockParticipantCallbackInfo data) { }

}

