namespace Framework.Replication.Data.Primitive;

[Nullable(0)]
[NullableContext(1)]
public abstract class BasePrimitiveData : IPrimitiveData<T>, IData, IPrimitiveDataProvider
{
	protected readonly IPrimitiveSerializer<T> _serializer; //Field offset: 0x0
	[Nullable(2)]
	protected T _value; //Field offset: 0x0
	[CompilerGenerated]
	[Nullable(2)]
	private PrimitiveDataProviderChangedHandler Changed; //Field offset: 0x0

	[Nullable(2)]
	private event PrimitiveDataProviderChangedHandler Changed
	{
		[CompilerGenerated]
		[NullableContext(2)]
		private add { } //Length: 158
		[CompilerGenerated]
		[NullableContext(2)]
		private remove { } //Length: 158
	}

	private override event PrimitiveDataProviderChangedHandler Framework.Replication.Provider.Data.IPrimitiveDataProvider.Changed
	{
		private add { } //Length: 158
		private remove { } //Length: 158
	}

	public abstract bool IsDefault
	{
		 get { } //Length: 0
	}

	[Nullable(2)]
	public override T Value
	{
		[NullableContext(2)]
		 get { } //Length: 5
		[NullableContext(2)]
		 set { } //Length: 28
	}

	protected BasePrimitiveData`1(IPrimitiveSerializer<T> serializer) { }

	[CompilerGenerated]
	[NullableContext(2)]
	private void add_Changed(PrimitiveDataProviderChangedHandler value) { }

	private override void Framework.Replication.Provider.Data.IPrimitiveDataProvider.add_Changed(PrimitiveDataProviderChangedHandler value) { }

	private override void Framework.Replication.Provider.Data.IPrimitiveDataProvider.remove_Changed(PrimitiveDataProviderChangedHandler value) { }

	public abstract bool get_IsDefault() { }

	[NullableContext(2)]
	public override T get_Value() { }

	public abstract bool ReadBinary(IBinaryReadStream stream) { }

	[CompilerGenerated]
	[NullableContext(2)]
	private void remove_Changed(PrimitiveDataProviderChangedHandler value) { }

	[NullableContext(2)]
	public override void set_Value(T value) { }

	public abstract bool TryReadValue(IValue value) { }

	public override TOut Visit(IInOutDataVisitor<TIn, TOut> visitor, TIn arg) { }

	public override void Visit(IInDataVisitor<TIn> visitor, TIn arg) { }

	public override TOut Visit(IOutDataVisitor<TOut> visitor) { }

	public abstract void WriteBinary(IBinaryWriteStream stream) { }

	public abstract void WriteValue(IStream stream) { }

}

