namespace Models.Models.OwnedClanConquestItemsModel;

public abstract class OwnedClanConquestItemsModel : IOwnedClanConquestItemsModel<TItem>
{
	protected readonly DictionaryData<TItem, TItemData> _data; //Field offset: 0x0

	public override int Count
	{
		 get { } //Length: 42
	}

	public override IEnumerable<TItem> OwnedItems
	{
		 get { } //Length: 42
	}

	protected OwnedClanConquestItemsModel`2(DictionaryData<TItem, TItemData> data) { }

	public override void Add(TItem description) { }

	public abstract void ChangeClanBattleStartOffsetIndex(TItem description, int startOffsetIndex) { }

	public abstract void ClearItemCashReward(TItem description) { }

	public override bool Contains(TItem description) { }

	public override int get_Count() { }

	public override IEnumerable<TItem> get_OwnedItems() { }

	public abstract int GetClanBattleStartOffsetIndex(TItem description) { }

	public abstract int GetItemCashReward(TItem description) { }

	public override void Remove(TItem description) { }

	public abstract void SetItemCashReward(TItem description, int amount) { }

}

