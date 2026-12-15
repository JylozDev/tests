namespace Game.Battle;

public class BattleTextureQualityUpdater : IUpdater
{
	private readonly BattleModel _battleModel; //Field offset: 0x10
	private readonly GlobalModel _globalModel; //Field offset: 0x18
	private TextureQuality _textureQuality; //Field offset: 0x20
	private bool _isChangedQualityMax; //Field offset: 0x2C

	public BattleTextureQualityUpdater(BattleModel battleModel, GlobalModel globalModel, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__4_0() { }

	private void ApplyChangedQuality() { }

	private bool IsChangedQualityMax() { }

	public override void Update() { }

}

