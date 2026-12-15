namespace Game.Battle.Player;

public class BattleChatRestrictionUpdater : IUpdater
{
	private readonly BattleModeDescription _battleMode; //Field offset: 0x10
	private readonly ChatRestrictionModel _chatRestrictionModel; //Field offset: 0x18
	private readonly BattleModel _battleModel; //Field offset: 0x20

	public BattleChatRestrictionUpdater(GlobalModel globalModel, BattleModel battleModel) { }

	public override void Update() { }

}

