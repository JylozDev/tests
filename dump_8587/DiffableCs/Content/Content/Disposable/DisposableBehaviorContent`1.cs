namespace Content.Disposable;

public class DisposableBehaviorContent : IDisposableContent<T>, IDisposable
{
	private readonly IDisposeBehavior<T> _behavior; //Field offset: 0x0
	[CompilerGenerated]
	private readonly T <Value>k__BackingField; //Field offset: 0x0

	public override T Value
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DisposableBehaviorContent`1(T value, IDisposeBehavior<T> behavior) { }

	public override void Dispose() { }

	[CompilerGenerated]
	public override T get_Value() { }

}

