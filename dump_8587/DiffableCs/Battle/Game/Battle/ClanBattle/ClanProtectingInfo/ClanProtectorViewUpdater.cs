namespace Game.Battle.ClanBattle.ClanProtectingInfo;

public class ClanProtectorViewUpdater : IUpdater
{
	private readonly ClanConquestObjectTypeDescription _objectType; //Field offset: 0x10
	private readonly ClanInfoProtectorView _protectorView; //Field offset: 0x18
	private readonly IRealmInfoSourceModel _realmInfoSourceModel; //Field offset: 0x20
	private readonly RealmInfoModel _realmInfoModel; //Field offset: 0x28
	private readonly ClanEmblemViewDescriptions _clanEmblemViewDescriptions; //Field offset: 0x30
	private bool _isInitialized; //Field offset: 0x38

	public ClanProtectorViewUpdater(GlobalModel globalModel, ClanConquestObjectTypeDescription objectType, ClanInfoProtectorView protectorView, ClanEmblemViewDescriptions clanEmblemViewDescriptions) { }

	public override void Update() { }

	private void UpdateProtectorView() { }

}

