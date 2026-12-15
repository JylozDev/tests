namespace Tripolygon.UModelerX.Runtime;

public class SuppressibleObservableCollection : ObservableCollection<T>
{
	private sealed class SuppressScope : IDisposable
	{
		private SuppressibleObservableCollection<T> _owner; //Field offset: 0x0

		public SuppressScope(SuppressibleObservableCollection<T> owner) { }

		public override void Dispose() { }

	}

	private int _suppressDepth; //Field offset: 0x0

	public bool IsNotificationSuppressed
	{
		 get { } //Length: 8
	}

	public SuppressibleObservableCollection`1() { }

	public SuppressibleObservableCollection`1(IEnumerable<T> collection) { }

	public SuppressibleObservableCollection`1(List<T> list) { }

	public IDisposable BeginSuppress() { }

	public bool get_IsNotificationSuppressed() { }

	public void NotifyReset() { }

	protected virtual void OnCollectionChanged(NotifyCollectionChangedEventArgs e) { }

	protected virtual void OnPropertyChanged(PropertyChangedEventArgs e) { }

}

