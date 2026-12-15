namespace Game.Battle.Use;

public class KeyboardUseViewUpdater : IUpdater
{
	private const int _disableState = 0; //Field offset: 0x0
	private const int _enableState = 1; //Field offset: 0x0
	private readonly PreferredTargetModel _targetModel; //Field offset: 0x10
	private readonly KeyboardUseView _useView; //Field offset: 0x18
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x20
	private int _previousActionIndex; //Field offset: 0x28
	private int _previousIndex; //Field offset: 0x2C

	public KeyboardUseViewUpdater(PreferredTargetModel targetModel, KeyboardUseView useView, GlobalUISoundModel uiSoundModel) { }

	public override void Update() { }

}

