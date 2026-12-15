namespace Game.Global;

public class MoneySoundUpdater : IUpdater
{
	private readonly ICoinsReadonlyModel _coinsModel; //Field offset: 0x10
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x18
	private readonly ICoinsReadonlyModel _cryptoCoinsModel; //Field offset: 0x20
	private int _cryptoCoins; //Field offset: 0x28
	private int _coins; //Field offset: 0x2C

	public MoneySoundUpdater(ICoinsReadonlyModel coinsModel, GlobalUISoundModel uiSoundModel, ICoinsReadonlyModel cryptoCoinsModel) { }

	public override void Update() { }

}

