namespace Tripolygon.UModeler.Extensions;

[Extension]
public static class ObservableCollectionExtensions
{

	[Extension]
	public static void AddRange(ObservableCollection<T> collection, IEnumerable<T> enumerable) { }

	[Extension]
	public static void Sort(ObservableCollection<T> collection, Comparison<T> comparison) { }

	[Extension]
	public static void Sort(ObservableCollection<T> collection, IList<T> sortList) { }

	[Extension]
	public static void Sync(ObservableCollection<T> collection, IList<T> itemList) { }

}

