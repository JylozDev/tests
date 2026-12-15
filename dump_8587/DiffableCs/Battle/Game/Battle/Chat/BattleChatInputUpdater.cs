namespace Game.Battle.Chat;

public class BattleChatInputUpdater : IUpdater
{
	private readonly InputModel _inputModel; //Field offset: 0x10
	private readonly BattleModel _battleModel; //Field offset: 0x18
	private readonly GlobalModel _globalModel; //Field offset: 0x20

	public BattleChatInputUpdater(BattleModel battleModel, GlobalModel globalModel) { }

	public override void Update() { }

}

