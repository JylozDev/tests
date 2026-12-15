namespace Game.Battle.EntityModel.Player;

public class ArmorDestroySoundUpdater : IUpdater
{
	private readonly DamageArmorModel _damageArmorModel; //Field offset: 0x10
	private readonly Dictionary<Int32, BattleCharacterModel> _battleCharacterModels; //Field offset: 0x18
	private readonly GameObject _soundEmitter; //Field offset: 0x20
	private readonly Event _destroyArmor; //Field offset: 0x28
	private readonly Dictionary<Int32, Int64> _destroyArmorTime; //Field offset: 0x30

	public ArmorDestroySoundUpdater(DamageArmorModel damageArmorModel, Dictionary<Int32, BattleCharacterModel> battleCharacterModels, GameObject soundEmitter, Event destroyArmor) { }

	private bool HasArmor(BattleCharacterModel model) { }

	private bool TryGetModel(int characterId, out BattleCharacterModel model) { }

	public override void Update() { }

}

