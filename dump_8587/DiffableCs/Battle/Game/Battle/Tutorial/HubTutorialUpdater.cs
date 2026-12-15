namespace Game.Battle.Tutorial;

public class HubTutorialUpdater : IUpdater
{
	private readonly IUpdater _updater; //Field offset: 0x10

	public HubTutorialUpdater(TutorialModel tutorialModel, BattleModel battleModel, BattleModeDescription battleMode, LocationScreenViewModel locationScreenViewModel, PartyModel partyModel, Dictionary<Int32, VehicleEntityView> vehicleEntityViews, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

