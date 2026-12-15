namespace Content.Disposable;

public class DisposableContent : IDisposableContent<T>, IDisposable
{
	private readonly Action _disposeAction; //Field offset: 0x0
	[CompilerGenerated]
	private readonly T <Value>k__BackingField; //Field offset: 0x0

	public override T Value
	{
		[CompilerGenerated]
		 get { } //Length: 172
	}

	public DisposableContent`1(T value, Action disposeAction) { }

	public override void Dispose() { }

	[CompilerGenerated]
	public override T get_Value() { }

}

