namespace Game.Battle.Target;

[DefaultMember("Item")]
[Obsolete("ITargetProvider позволяет работать с List<ITargetActions>. Класс является устаревшей реализацией нескольких экшенов")]
public class TargetActionItems : ITargetActionItems, IReadOnlyList<ITargetActionItem>, IEnumerable<ITargetActionItem>, IEnumerable, IReadOnlyCollection<ITargetActionItem>
{
	private readonly List<ITargetActionItem> _items; //Field offset: 0x10

	public override int Count
	{
		 get { } //Length: 60
	}

	public override ITargetActionItem Item
	{
		 get { } //Length: 81
	}

	public TargetActionItems(List<ITargetActionItem> items) { }

	public override int get_Count() { }

	public override ITargetActionItem get_Item(int index) { }

	public override IEnumerator<ITargetActionItem> GetEnumerator() { }

	public override void Resort() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

