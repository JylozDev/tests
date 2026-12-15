namespace Game.Battle.EntityModel.Player.Shoot;

public class PlayerDamageToCharacterPopupUpdater : IUpdater
{
	private readonly Dictionary<Int32, BattleCharacterModel> _battleCharacterModels; //Field offset: 0x10
	private readonly DamageModel _damageModel; //Field offset: 0x18
	private readonly TimeModel _time; //Field offset: 0x20
	private readonly PredictHitsModel _predictHitsModel; //Field offset: 0x28
	private readonly PopupDamageModel _popupDamageModel; //Field offset: 0x30
	private readonly BattleCameraModel _cameraModel; //Field offset: 0x38
	private long _lastTickIndex; //Field offset: 0x40

	public PlayerDamageToCharacterPopupUpdater(Dictionary<Int32, BattleCharacterModel> battleCharacterModels, DamageModel damageModel, TimeModel time, PlayerClientModel clientModel, BattleCameraModel cameraModel) { }

	private void AddPopup(BattleCharacterModel model, in Vector3 position, bool isBadPrediction, int damage, bool isHead, bool isArmor) { }

	public override void Update() { }

}

