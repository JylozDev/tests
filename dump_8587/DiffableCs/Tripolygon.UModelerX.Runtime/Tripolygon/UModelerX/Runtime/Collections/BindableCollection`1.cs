namespace Tripolygon.UModelerX.Runtime.Collections;

public class BindableCollection : Collection<T>, INotifyCollectionChanged, INotifyPropertyChanged
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<T> <>9; //Field offset: 0x0
		public static Func<T, T> <>9__14_0; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal T <Refresh>b__14_0(T item) { }

	}

	private IList<T> list; //Field offset: 0x0
	[CompilerGenerated]
	private NotifyCollectionChangedEventHandler CollectionChanged; //Field offset: 0x0
	[CompilerGenerated]
	private PropertyChangedEventHandler PropertyChanged; //Field offset: 0x0

	public override event NotifyCollectionChangedEventHandler CollectionChanged
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public override event PropertyChangedEventHandler PropertyChanged
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public IList<T> List
	{
		 get { } //Length: 5
	}

	public BindableCollection`1() { }

	public BindableCollection`1(IList<T> list) { }

	[CompilerGenerated]
	public override void add_CollectionChanged(NotifyCollectionChangedEventHandler value) { }

	[CompilerGenerated]
	public override void add_PropertyChanged(PropertyChangedEventHandler value) { }

	public void Attach(IList<T> list) { }

	public void Attach() { }

	private void Base_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e) { }

	protected virtual void ClearItems() { }

	public void Detach(IList<T> list) { }

	public void Detach() { }

	public IList<T> get_List() { }

	protected virtual void InsertItem(int index, T item) { }

	protected override void OnAttach() { }

	protected override void OnCollectionChanged(NotifyCollectionChangedEventArgs e) { }

	protected override void OnDetach() { }

	protected void OnPropertyChanged(PropertyChangedEventArgs e) { }

	public void Refresh(Func<T, T> func) { }

	public void Refresh() { }

	[CompilerGenerated]
	public override void remove_CollectionChanged(NotifyCollectionChangedEventHandler value) { }

	[CompilerGenerated]
	public override void remove_PropertyChanged(PropertyChangedEventHandler value) { }

	protected virtual void RemoveItem(int index) { }

	protected virtual void SetItem(int index, T item) { }

}

