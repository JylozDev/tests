namespace Models.Models.OwnedClanConquestItemsModel;

public class OwnedClanConquestObjectsModel : OwnedClanConquestItemsModel<ClanConquestObjectTypeDescription, IPrimitiveData`1<Int32>>
{

	public OwnedClanConquestObjectsModel(DictionaryData<ClanConquestObjectTypeDescription, IPrimitiveData`1<Int32>> data) { }

	public virtual void ChangeClanBattleStartOffsetIndex(ClanConquestObjectTypeDescription description, int startOffsetIndex) { }

	public virtual void ClearItemCashReward(ClanConquestObjectTypeDescription description) { }

	public virtual int GetClanBattleStartOffsetIndex(ClanConquestObjectTypeDescription description) { }

	public virtual int GetItemCashReward(ClanConquestObjectTypeDescription description) { }

	public virtual void SetItemCashReward(ClanConquestObjectTypeDescription description, int amount) { }

}

