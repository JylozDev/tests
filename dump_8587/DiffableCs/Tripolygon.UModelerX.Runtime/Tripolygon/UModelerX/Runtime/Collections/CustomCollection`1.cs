namespace Tripolygon.UModelerX.Runtime.Collections;

public class CustomCollection : ObservableCollection<T>
{
	private int currentIndex; //Field offset: 0x0
	private readonly HashSet<Int32> selectedIndices; //Field offset: 0x0
	private IList<T> list; //Field offset: 0x0
	protected bool offPropertyChagned; //Field offset: 0x0

	public event PropertyChangedEventHandler PropertyChanged
	{
		 add { } //Length: 41
		 remove { } //Length: 41
	}

	public int CurrentIndex
	{
		 get { } //Length: 4
		 set { } //Length: 335
	}

	public T CurrentItem
	{
		 get { } //Length: 102
		 set { } //Length: 403
	}

	public IList<T> List
	{
		 get { } //Length: 5
	}

	public IReadOnlyCollection<Int32> SelectedIndices
	{
		 get { } //Length: 5
	}

	public IReadOnlyCollection<T> SelectedItems
	{
		 get { } //Length: 523
	}

	public CustomCollection`1(IList<T> list) { }

	public void add_PropertyChanged(PropertyChangedEventHandler value) { }

	public void AddSelectedIndex(int index) { }

	public void Attach(IList<T> list) { }

	private void Base_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e) { }

	protected virtual void ClearItems() { }

	public void ClearSelection() { }

	public void Detach() { }

	public int get_CurrentIndex() { }

	public T get_CurrentItem() { }

	public IList<T> get_List() { }

	public IReadOnlyCollection<Int32> get_SelectedIndices() { }

	public IReadOnlyCollection<T> get_SelectedItems() { }

	protected virtual void InsertItem(int index, T item) { }

	protected override void OnAttach() { }

	protected virtual void OnCollectionChanged(NotifyCollectionChangedEventArgs e) { }

	public void remove_PropertyChanged(PropertyChangedEventHandler value) { }

	protected virtual void RemoveItem(int index) { }

	public void RemoveSelectedIndex(int index) { }

	public void set_CurrentIndex(int value) { }

	public void set_CurrentItem(T value) { }

	protected virtual void SetItem(int index, T item) { }

	public void SetSelectedIndices(IEnumerable<Int32> indices) { }

}

