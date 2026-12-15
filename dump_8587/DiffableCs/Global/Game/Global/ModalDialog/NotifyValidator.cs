namespace Game.Global.ModalDialog;

public sealed class NotifyValidator : MulticastDelegate
{

	public NotifyValidator(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(string value, out IText error, AsyncCallback callback, object object) { }

	public override bool EndInvoke(out IText error, IAsyncResult result) { }

	public override bool Invoke(string value, out IText error) { }

}

