namespace Game.Battle.Inputs;

public class SwapInputCommandUpdater : IUpdater
{
	private readonly InputModel _sprintInputModel; //Field offset: 0x10
	private readonly InputModel _aimInputModel; //Field offset: 0x18
	private readonly InputModel _crouchInputModel; //Field offset: 0x20
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x28
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x30
	private readonly InputIntentionModel _sprintIntentionModel; //Field offset: 0x38
	private bool _oldSprintTriggered; //Field offset: 0x40
	private bool _oldSprintIntention; //Field offset: 0x41

	public SwapInputCommandUpdater(InputModel sprintInputModel, InputModel aimInputModel, InputModel crouchInputModel, IBattleEntitiesModel battleEntitiesModel, BattleInputModel battleInputModel, InputIntentionModel sprintIntentionModel) { }

	private bool CheckSprintAvailable(ItemActionProcessModel itemActionProcess) { }

	public override void Update() { }

}

