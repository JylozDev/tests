namespace Game.UI;

public class PointerItemsModel
{
	private readonly Dictionary<T, PointerButtonView> _items; //Field offset: 0x0
	[CompilerGenerated]
	private readonly ReadOnlyDictionaryNonAlloc<T, PointerButtonView> <Items>k__BackingField; //Field offset: 0x0

	public ReadOnlyDictionaryNonAlloc<T, PointerButtonView> Items
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PointerItemsModel`1() { }

	public void Add(T model, PointerButtonView view) { }

	public void Clear() { }

	[CompilerGenerated]
	public ReadOnlyDictionaryNonAlloc<T, PointerButtonView> get_Items() { }

	public bool Remove(T model) { }

}

