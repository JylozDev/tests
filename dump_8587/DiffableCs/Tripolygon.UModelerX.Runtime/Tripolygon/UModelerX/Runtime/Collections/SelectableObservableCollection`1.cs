namespace Tripolygon.UModelerX.Runtime.Collections;

public class SelectableObservableCollection : BindableCollection<T>
{
	private int currentIndex; //Field offset: 0x0

	public event PropertyChangedEventHandler PropertyChanged
	{
		 add { } //Length: 38
		 remove { } //Length: 38
	}

	public int CurrentIndex
	{
		 get { } //Length: 4
		 set { } //Length: 332
	}

	public T CurrentItem
	{
		 get { } //Length: 32
		 set { } //Length: 397
	}

	public SelectableObservableCollection`1(IList<T> list) { }

	public void add_PropertyChanged(PropertyChangedEventHandler value) { }

	protected virtual void ClearItems() { }

	public int get_CurrentIndex() { }

	public T get_CurrentItem() { }

	protected virtual void OnCollectionChanged(NotifyCollectionChangedEventArgs e) { }

	public void remove_PropertyChanged(PropertyChangedEventHandler value) { }

	protected virtual void RemoveItem(int index) { }

	public void set_CurrentIndex(int value) { }

	public void set_CurrentItem(T value) { }

}

