namespace Core;

public class RegisterDisposable : IRegisterDisposable, IDisposable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal List<Action> <.cctor>b__12_0() { }

		internal List<Action> <.cctor>b__12_1() { }

		internal List<Action> <.cctor>b__12_2() { }

	}

	internal enum Size : int
	{
		Small = 0,
		Big = 1,
		Giant = 2,
	}

	private static Pool<List`1<Action>> _poolGiant; //Field offset: 0x0
	private static Pool<List`1<Action>> _poolBig; //Field offset: 0x8
	private static Pool<List`1<Action>> _poolSmall; //Field offset: 0x10
	private readonly Size _size; //Field offset: 0x10
	private List<Action> _actions; //Field offset: 0x18
	private bool _disposed; //Field offset: 0x20

	public override bool IsDisposed
	{
		 get { } //Length: 5
	}

	private static RegisterDisposable() { }

	public RegisterDisposable(Size size = 0) { }

	public override void Dispose() { }

	public override bool get_IsDisposed() { }

	public override void Register(Action action) { }

}

