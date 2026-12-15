namespace Game.UI;

public class ClickableItemsModel : IClickableItemsModel
{
	private readonly Dictionary<T, CompositeButtonView> _items; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Dictionary<T, CompositeButtonView> <Items>k__BackingField; //Field offset: 0x0

	public Dictionary<T, CompositeButtonView> Items
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override IReadOnlyCollection<CompositeButtonView> Values
	{
		 get { } //Length: 42
	}

	public ClickableItemsModel`1() { }

	public void Add(T model, CompositeButtonView view) { }

	public void Clear() { }

	[CompilerGenerated]
	public Dictionary<T, CompositeButtonView> get_Items() { }

	public override IReadOnlyCollection<CompositeButtonView> get_Values() { }

	public bool Remove(T model) { }

}

