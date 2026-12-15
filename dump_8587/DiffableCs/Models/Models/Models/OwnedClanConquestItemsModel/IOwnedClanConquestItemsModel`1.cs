namespace Models.Models.OwnedClanConquestItemsModel;

public interface IOwnedClanConquestItemsModel
{

	public int Count
	{
		 get { } //Length: 0
	}

	public IEnumerable<T> OwnedItems
	{
		 get { } //Length: 0
	}

	public void Add(T description) { }

	public void ChangeClanBattleStartOffsetIndex(T description, int startOffsetIndex) { }

	public void ClearItemCashReward(T description) { }

	public bool Contains(T description) { }

	public int get_Count() { }

	public IEnumerable<T> get_OwnedItems() { }

	public int GetClanBattleStartOffsetIndex(T description) { }

	public int GetItemCashReward(T description) { }

	public void Remove(T description) { }

	public void SetItemCashReward(T description, int amount) { }

}

