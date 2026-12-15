namespace Game.Battle.Player;

public class BattleMoneySoundUpdater : IUpdater
{
	private readonly CoinsModel _copSalaryModel; //Field offset: 0x10
	private readonly CoinsModel _coinsModel; //Field offset: 0x18
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x20
	private readonly HealthModel _healthModel; //Field offset: 0x28
	private readonly CoinsModel _cryptoCoinsModel; //Field offset: 0x30
	private int _cryptoCoins; //Field offset: 0x38
	private int _coins; //Field offset: 0x3C
	private int _copSalary; //Field offset: 0x40

	public BattleMoneySoundUpdater(CoinsModel coinsModel, GlobalUISoundModel uiSoundModel, HealthModel healthModel, CoinsModel cryptoCoinsModel, CoinsModel copSalaryModel) { }

	public override void Update() { }

}

