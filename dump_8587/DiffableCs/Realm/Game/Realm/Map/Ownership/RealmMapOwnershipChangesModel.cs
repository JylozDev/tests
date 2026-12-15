namespace Game.Realm.Map.Ownership;

public class RealmMapOwnershipChangesModel
{
	public readonly HashSet<SectorDescription> NewSectorOwners; //Field offset: 0x10
	public readonly Dictionary<SectorDescription, HashSet`1<SettlementDescription>> NewSettlements; //Field offset: 0x18

	public bool HasChanges
	{
		 get { } //Length: 109
	}

	public RealmMapOwnershipChangesModel() { }

	public bool get_HasChanges() { }

}

