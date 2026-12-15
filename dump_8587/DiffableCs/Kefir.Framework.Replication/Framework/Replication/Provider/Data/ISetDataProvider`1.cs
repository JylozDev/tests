namespace Framework.Replication.Provider.Data;

[NullableContext(1)]
public interface ISetDataProvider
{

	public event SetDataProviderAddedHandler<T> Added
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event SetDataProviderClearingHandler Clearing
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event SetDataProviderRemovedHandler<T> Removed
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public int Capacity
	{
		 get { } //Length: 0
	}

	public int Count
	{
		 get { } //Length: 0
	}

	public IPrimitiveSerializer<T> Serializer
	{
		 get { } //Length: 0
	}

	public bool Add(T item) { }

	[CompilerGenerated]
	public void add_Added(SetDataProviderAddedHandler<T> value) { }

	[CompilerGenerated]
	public void add_Clearing(SetDataProviderClearingHandler value) { }

	[CompilerGenerated]
	public void add_Removed(SetDataProviderRemovedHandler<T> value) { }

	public void Clear() { }

	public int get_Capacity() { }

	public int get_Count() { }

	public IPrimitiveSerializer<T> get_Serializer() { }

	public Enumerator<T> GetEnumerator() { }

	public bool Remove(T item) { }

	[CompilerGenerated]
	public void remove_Added(SetDataProviderAddedHandler<T> value) { }

	[CompilerGenerated]
	public void remove_Clearing(SetDataProviderClearingHandler value) { }

	[CompilerGenerated]
	public void remove_Removed(SetDataProviderRemovedHandler<T> value) { }

}

