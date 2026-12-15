namespace Game.Battle.DeathDialog;

public class DeathDialogSendAutoRespawnMessageUpdater : IUpdater
{
	private readonly DeathScreenModel _model; //Field offset: 0x10
	private readonly INow _now; //Field offset: 0x18
	private readonly PlayerRoleDescription _role; //Field offset: 0x20
	private readonly BattleModeDescription _battleMode; //Field offset: 0x28
	private readonly GlobalModel _globalModel; //Field offset: 0x30
	private readonly CharacterDeathModel _deathModel; //Field offset: 0x38

	public DeathDialogSendAutoRespawnMessageUpdater(DeathScreenModel model, INow now, PlayerRoleDescription role, CharacterDeathModel deathModel, GlobalModel globalModel) { }

	public override void Update() { }

}

