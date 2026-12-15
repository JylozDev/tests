namespace Framework.Replication.Provider.Data;

[DefaultMember("Item")]
[NullableContext(1)]
public interface IListDataProvider
{

	public event ListDataProviderAddedHandler<T> Added
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event ListDataProviderClearedHandler Cleared
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event ListDataProviderRemovedHandler Removed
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

	public T Item
	{
		 get { } //Length: 0
	}

	public T Add() { }

	[CompilerGenerated]
	public void add_Added(ListDataProviderAddedHandler<T> value) { }

	[CompilerGenerated]
	public void add_Cleared(ListDataProviderClearedHandler value) { }

	[CompilerGenerated]
	public void add_Removed(ListDataProviderRemovedHandler value) { }

	public void Clear() { }

	public int get_Capacity() { }

	public int get_Count() { }

	public T get_Item(int index) { }

	[CompilerGenerated]
	public void remove_Added(ListDataProviderAddedHandler<T> value) { }

	[CompilerGenerated]
	public void remove_Cleared(ListDataProviderClearedHandler value) { }

	[CompilerGenerated]
	public void remove_Removed(ListDataProviderRemovedHandler value) { }

	public void RemoveLast(int count) { }

}

