namespace Game.Battle.EntityModel.Player;

public class AimArmorViewUpdater : IUpdater
{
	private readonly DamageArmorModel _damageArmorModel; //Field offset: 0x10
	private readonly Dictionary<Int32, BattleCharacterModel> _battleCharacterModels; //Field offset: 0x18
	private readonly AimPointerIconView _aimPointerIconView; //Field offset: 0x20
	private readonly HealthModel _health; //Field offset: 0x28
	private readonly KillOtherCharacterModel _killOtherCharacter; //Field offset: 0x30
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"id", "ts"})]
	private ValueTuple<Int32, Int64> _oldAnim; //Field offset: 0x38

	public AimArmorViewUpdater(DamageArmorModel damageArmorModel, Dictionary<Int32, BattleCharacterModel> battleCharacterModels, AimPointerIconView aimPointerIconView, HealthModel health, KillOtherCharacterModel killOtherCharacter, DeviceModel deviceModel) { }

	public override void Update() { }

}

