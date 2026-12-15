namespace Game.Battle.EntityModel.Player;

public class DamageArmorModelUpdater : IUpdater
{
	private readonly DamageModel _damageModel; //Field offset: 0x10
	private readonly DamageArmorModel _damageArmorModel; //Field offset: 0x18
	private readonly TimeModel _time; //Field offset: 0x20
	private readonly int _armorTickTime; //Field offset: 0x28
	private readonly INow _now; //Field offset: 0x30
	private readonly List<Int32> _removeList; //Field offset: 0x38

	public DamageArmorModelUpdater(DamageModel damageModel, DamageArmorModel damageArmorModel, TimeModel time, float armorVisibleTime) { }

	public override void Update() { }

}

