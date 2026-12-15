namespace System.Data;

public sealed class StateChangeEventHandler : MulticastDelegate
{

	public StateChangeEventHandler(object object, IntPtr method) { }

	public override void Invoke(object sender, StateChangeEventArgs e) { }

}

