namespace Game.Battle.DeathDialog;

public class BattleDeathScreenIntentionUpdater : IUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly DeathScreenModel _deathScreenModel; //Field offset: 0x18
	private readonly ChatDialogModel _chatDialogModel; //Field offset: 0x20
	private readonly INow _now; //Field offset: 0x28
	private bool _isDead; //Field offset: 0x30
	private bool _isSurrendered; //Field offset: 0x31

	public BattleDeathScreenIntentionUpdater(DeathScreenModel deathScreenModel, ChatDialogModel chatDialogModel, IBattleEntitiesModel battleEntitiesModel, INow now) { }

	public override void Update() { }

}

