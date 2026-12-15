namespace Game.Battle.Target;

[DefaultMember("Item")]
[Obsolete("Использовать логику вариантов, вместо этого класса. См примеры в LootNodesTargetActions & BuilderDoorWithBlindsTargetActions")]
public class UnlockTargetActionItems : ITargetActionItems, IReadOnlyList<ITargetActionItem>, IEnumerable<ITargetActionItem>, IEnumerable, IReadOnlyCollection<ITargetActionItem>
{
	private readonly Func<Boolean> _alarmEnabled; //Field offset: 0x10
	private readonly ITargetActionItem _unlock; //Field offset: 0x18
	private readonly ITargetActionItem _unlockWithLockpick; //Field offset: 0x20
	private readonly List<ITargetActionItem> _items; //Field offset: 0x28

	public override int Count
	{
		 get { } //Length: 60
	}

	public override ITargetActionItem Item
	{
		 get { } //Length: 81
	}

	public UnlockTargetActionItems(Func<Boolean> alarmEnabled, ITargetActionItem unlock, ITargetActionItem unlockWithLockpick) { }

	public override int get_Count() { }

	public override ITargetActionItem get_Item(int index) { }

	public override IEnumerator<ITargetActionItem> GetEnumerator() { }

	public override void Resort() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

