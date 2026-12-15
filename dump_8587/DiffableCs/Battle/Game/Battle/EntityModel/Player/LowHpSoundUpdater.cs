namespace Game.Battle.EntityModel.Player;

public class LowHpSoundUpdater : IUpdater
{
	private readonly HealthModel _health; //Field offset: 0x10
	private readonly KnockoutModel _knockoutModel; //Field offset: 0x18
	private readonly RTPC _playerHp; //Field offset: 0x20
	private int _healthAmount; //Field offset: 0x28

	public LowHpSoundUpdater(HealthModel health, KnockoutModel knockoutModel, RTPC playerHp) { }

	public override void Update() { }

}

