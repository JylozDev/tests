namespace Game.Battle.Buffs;

public class PartyBuffModelUpdater : IUpdater
{
	private readonly PartyBuffModel _model; //Field offset: 0x10
	private readonly PartyModel _partyModel; //Field offset: 0x18
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private readonly BattlePartyModeDescription _battlePartyMode; //Field offset: 0x28
	private bool _hasAuthority; //Field offset: 0x30

	public PartyBuffModelUpdater(PartyBuffModel model, PartyModel partyModel, IBattleEntitiesModel battleEntitiesModel, BattlePartyModeDescription battlePartyMode, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__5_0() { }

	public override void Update() { }

}

