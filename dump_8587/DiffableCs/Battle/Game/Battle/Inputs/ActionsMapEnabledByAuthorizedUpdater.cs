namespace Game.Battle.Inputs;

public class ActionsMapEnabledByAuthorizedUpdater : IUpdater
{
	private readonly BattleModel _battleModel; //Field offset: 0x10
	private readonly RoomConnectionInfo _roomConnectionInfo; //Field offset: 0x18
	private readonly InputEnabledModel _actionMap; //Field offset: 0x20
	private bool _enabled; //Field offset: 0x28

	public ActionsMapEnabledByAuthorizedUpdater(BattleModel battleModel, RoomConnectionInfo roomConnectionInfo, InputEnabledModel actionMap, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__4_0() { }

	public override void Update() { }

}

