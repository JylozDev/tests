namespace Game.Battle.EntityModel.Player;

public class DeathModelUpdater : IUpdater
{
	private readonly BattleCharacterModel _model; //Field offset: 0x10
	private readonly ClientCodexModel _codexModel; //Field offset: 0x18
	private readonly ClientCharacterSlotsModel _characterSlotsModel; //Field offset: 0x20
	private readonly Dictionary<Int32, BattleCharacterModel> _battleCharacterModels; //Field offset: 0x28
	private readonly HealthModel _healthModel; //Field offset: 0x30
	private bool _isDead; //Field offset: 0x38

	public DeathModelUpdater(PlayerEntityModel player, GlobalModel globalModel, ClientCharacterSlotsModel characterSlotsModel, Dictionary<Int32, BattleCharacterModel> battleCharacterModels, HealthModel healthModel) { }

	public override void Update() { }

}

