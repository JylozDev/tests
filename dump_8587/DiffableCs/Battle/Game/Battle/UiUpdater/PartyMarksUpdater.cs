namespace Game.Battle.UiUpdater;

public class PartyMarksUpdater : IUpdater
{
	private readonly IUpdater _updaters; //Field offset: 0x10

	public PartyMarksUpdater(BattleModel battleModel, PartyModel partyModel, IBattleEntitiesModel battleEntitiesModel, TimeModel time, MarkerViewDescriptions markerViewDescriptions, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

