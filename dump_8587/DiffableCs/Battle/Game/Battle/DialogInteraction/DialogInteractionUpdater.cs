namespace Game.Battle.DialogInteraction;

public class DialogInteractionUpdater : IUpdater
{
	private readonly List<IUpdater> _updaters; //Field offset: 0x10

	public DialogInteractionUpdater(GlobalModel globalModel, BattleModel battleModel, BattleModeDescription battleMode, BattleScreenContent battleScreenContent, ITargetSubsystem targetSubsystem, LocationScreenViewModel locationScreenViewModel, IReadOnlyDictionary<Int32, BattleCharacterEntityView> characterEntityViews, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

