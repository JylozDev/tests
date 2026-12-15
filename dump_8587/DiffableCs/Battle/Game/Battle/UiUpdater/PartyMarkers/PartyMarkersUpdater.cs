namespace Game.Battle.UiUpdater.PartyMarkers;

public class PartyMarkersUpdater : IUpdater
{
	private readonly IUpdater _updater; //Field offset: 0x10

	public PartyMarkersUpdater(BattleModel battleModel, GlobalModel globalModel, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

