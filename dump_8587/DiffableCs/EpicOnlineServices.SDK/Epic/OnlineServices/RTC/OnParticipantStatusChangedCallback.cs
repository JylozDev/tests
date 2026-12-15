namespace Epic.OnlineServices.RTC;

public sealed class OnParticipantStatusChangedCallback : MulticastDelegate
{

	public OnParticipantStatusChangedCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref ParticipantStatusChangedCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref ParticipantStatusChangedCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref ParticipantStatusChangedCallbackInfo data) { }

}

