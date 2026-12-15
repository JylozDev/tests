namespace Tripolygon.UModeler.UI.Input;

public interface IAction
{

	public event EventHandler CanInvokeChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	public void add_CanInvokeChanged(EventHandler value) { }

	public bool CanInvoke(object parameter) { }

	public void Invoke(object parameter) { }

	[CompilerGenerated]
	public void remove_CanInvokeChanged(EventHandler value) { }

}

