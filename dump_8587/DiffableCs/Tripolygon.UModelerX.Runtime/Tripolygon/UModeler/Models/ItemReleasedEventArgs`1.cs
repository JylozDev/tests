namespace Tripolygon.UModeler.Models;

public class ItemReleasedEventArgs : ItemEventArgs<T>
{
	[CompilerGenerated]
	private readonly bool <IsDestroyed>k__BackingField; //Field offset: 0x0

	public bool IsDestroyed
	{
		[CompilerGenerated]
		 get { } //Length: 39
	}

	public ItemReleasedEventArgs`1(T item, bool isDestroyed) { }

	[CompilerGenerated]
	public bool get_IsDestroyed() { }

}

