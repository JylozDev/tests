namespace Models.Models.OwnedClanConquestItemsModel;

public class OwnedClanConquestSectorsModel : OwnedClanConquestItemsModel<SectorDescription, OwnedClanConquestSectorData>
{

	public OwnedClanConquestSectorsModel(DictionaryData<SectorDescription, OwnedClanConquestSectorData> data) { }

	public virtual void ChangeClanBattleStartOffsetIndex(SectorDescription description, int startOffsetIndex) { }

	public virtual void ClearItemCashReward(SectorDescription description) { }

	public virtual int GetClanBattleStartOffsetIndex(SectorDescription description) { }

	public virtual int GetItemCashReward(SectorDescription description) { }

	public virtual void SetItemCashReward(SectorDescription description, int amount) { }

}

