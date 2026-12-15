namespace Game.Battle.Entities.Player.Updaters;

public class ReceiveDamageModelUpdater : IUpdater
{
	private readonly HealthModel _health; //Field offset: 0x10
	private readonly ReceivedDamageModel _receivedDamageModel; //Field offset: 0x18
	private readonly DisconnectInfoModel _disconnectInfoModel; //Field offset: 0x20
	private readonly TimeModel _time; //Field offset: 0x28
	private readonly ArmorModel _armor; //Field offset: 0x30
	private readonly HitsModel _hitsModel; //Field offset: 0x38
	private readonly IPrimitiveData<Int64> _nonLethalHitTs; //Field offset: 0x40
	private readonly KnockoutModel _knockout; //Field offset: 0x48
	private readonly CharacterImmuneStateModel _immuneModel; //Field offset: 0x50
	private int _oldHealth; //Field offset: 0x58
	private int _oldArmor; //Field offset: 0x5C
	private long _lastTs; //Field offset: 0x60
	private long _lastNonLethalHitTs; //Field offset: 0x68
	private bool _isKnockout; //Field offset: 0x70

	public ReceiveDamageModelUpdater(BattleCharacterModel model, ReceivedDamageModel receivedDamageModel, DisconnectInfoModel disconnectInfoModel, TimeModel time) { }

	public override void Update() { }

}

