namespace Game.Battle.Inputs;

public class PlayerCityInputStateUpdater : IInputHandler
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly ValueTuple<InputMask, IUpdater>[] _inCar; //Field offset: 0x18
	private readonly ValueTuple<InputMask, IUpdater>[] _inHelicopter; //Field offset: 0x20
	private readonly ValueTuple<InputMask, IUpdater>[] _inHiddenObject; //Field offset: 0x28
	private readonly ValueTuple<InputMask, IUpdater>[] _idle; //Field offset: 0x30
	private readonly ValueTuple<InputMask, IUpdater>[] _idleKnockout; //Field offset: 0x38
	private readonly ValueTuple<InputMask, IUpdater>[] _idleArrested; //Field offset: 0x40
	private readonly ValueTuple<InputMask, IUpdater>[] _idleSurrender; //Field offset: 0x48

	public override ValueTuple<InputMask, IUpdater>[] Handlers
	{
		 get { } //Length: 795
	}

	public override InputHandlerPriority Priority
	{
		 get { } //Length: 3
	}

	public PlayerCityInputStateUpdater(BattleModel battleModel, BattleActions actions, CharacterControlActions characterActions, IBattleUiView battleUiView, DeviceId deviceId, GlobalModel globalModel, BattleScreenContent battleScreenContent, ClickableItemsModel<CodexBuffsDescription> buffsClickableItemsModel, IRoomConnection battleRoomConnection, UpdaterPool updaterPool, IRegisterDisposable disposable) { }

	public override ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public override InputHandlerPriority get_Priority() { }

	private ValueTuple<InputMask, IUpdater>[] GetHandler(IUpdater mainAction, IUpdater mainLook, IUpdater movement, IUpdater back, IUpdater interact, IUpdater notification, IUpdater voiceChat) { }

}

