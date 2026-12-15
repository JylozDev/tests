namespace Framework.Replication.Provider.DataObserver.Dictionary;

[Nullable(0)]
[NullableContext(1)]
public class ObservedNode : IDataObserverListener
{
	private readonly IObservedNodeListener<T> _listener; //Field offset: 0x0
	public readonly T Key; //Field offset: 0x0
	public readonly IDataObserver Observer; //Field offset: 0x0
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private ObservedNode<T> <Previous>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private ObservedNode<T> <Next>k__BackingField; //Field offset: 0x0

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public ObservedNode<T> Next
	{
		[CompilerGenerated]
		 get { } //Length: 42
		[CompilerGenerated]
		 set { } //Length: 110
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public ObservedNode<T> Previous
	{
		[CompilerGenerated]
		 get { } //Length: 42
		[CompilerGenerated]
		 set { } //Length: 101
	}

	public ObservedNode`1(IObservedNodeListener<T> listener, T key, IData data, IDataObserverBuilder observerBuilder) { }

	private override void Framework.Replication.DataObserver.IDataObserverListener.Notify(IDataObserver observer) { }

	[CompilerGenerated]
	public ObservedNode<T> get_Next() { }

	[CompilerGenerated]
	public ObservedNode<T> get_Previous() { }

	[CompilerGenerated]
	public void set_Next(ObservedNode<T> value) { }

	[CompilerGenerated]
	public void set_Previous(ObservedNode<T> value) { }

}

