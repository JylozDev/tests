namespace Game.Battle;

public class CharacterStateUiUpdater : IUpdater
{
	private enum CharacterVariantState : int
	{
		Idle = 0,
		Dead = 1,
		InVehicleDriver = 2,
		InVehiclePassenger = 3,
		InsideHideObject = 4,
		Arrested = 5,
		ArrestedProcess = 6,
		Knockout = 7,
		IsSwimming = 8,
	}

	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly StateElementBase _uiStateGroup; //Field offset: 0x18
	private CharacterVariantState _oldState; //Field offset: 0x20

	public CharacterStateUiUpdater(IBattleEntitiesModel battleEntitiesModel, StateElementBase uiStateGroup) { }

	private CharacterVariantState GetState() { }

	public override void Update() { }

}

