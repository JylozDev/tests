namespace Tripolygon.UModeler.UI.Input;

public class RelayAction : IAction
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Object, Boolean> <>9__3_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <.ctor>b__3_0(object parameter) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public Action invoke; //Field offset: 0x10
		public Func<Boolean> canInvoke; //Field offset: 0x18

		public <>c__DisplayClass5_0() { }

		internal void <.ctor>b__0(object p) { }

		internal bool <.ctor>b__1(object p) { }

	}

	private readonly Func<Object, Boolean> canInvoke; //Field offset: 0x10
	private readonly Action<Object> invoke; //Field offset: 0x18
	private string name; //Field offset: 0x20
	[CompilerGenerated]
	private EventHandler CanInvokeChanged; //Field offset: 0x28

	public override event EventHandler CanInvokeChanged
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public string Name
	{
		 get { } //Length: 5
		 set { } //Length: 118
	}

	public RelayAction(Action<Object> invoke) { }

	public RelayAction(Action<Object> invoke, Func<Object, Boolean> canInvoke) { }

	public RelayAction(Action invoke, Func<Boolean> canInvoke) { }

	[CompilerGenerated]
	public override void add_CanInvokeChanged(EventHandler value) { }

	public string get_Name() { }

	public void InvokeCanInvokeChanged() { }

	[CompilerGenerated]
	public override void remove_CanInvokeChanged(EventHandler value) { }

	public void set_Name(string value) { }

	public virtual string ToString() { }

	private override bool Tripolygon.UModeler.UI.Input.IAction.CanInvoke(object parameter) { }

	private override void Tripolygon.UModeler.UI.Input.IAction.Invoke(object parameter) { }

}

