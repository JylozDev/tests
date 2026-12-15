namespace Game.Realm;

public class RealmChatRestrictionUpdater : IUpdater
{
	private readonly RegionUserModel _regionUserModel; //Field offset: 0x10
	private readonly RegionUserSettlementModel _settlementModel; //Field offset: 0x18
	private readonly IImprisonmentYearsReadonlyModel _imprisonmentYearsModel; //Field offset: 0x20
	private readonly ChatRestrictionModel _chatRestrictionModel; //Field offset: 0x28

	public RealmChatRestrictionUpdater(GlobalModel globalModel) { }

	public override void Update() { }

}

