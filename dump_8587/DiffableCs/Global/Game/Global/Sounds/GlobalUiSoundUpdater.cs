namespace Game.Global.Sounds;

public class GlobalUiSoundUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public IDisposable soundDisposable; //Field offset: 0x10

		public <>c__DisplayClass3_0() { }

		internal void <.ctor>b__0() { }

	}

	private readonly GlobalUISoundsViewDescription _soundsDescription; //Field offset: 0x10
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x18
	private readonly GameObject _uiEventObject; //Field offset: 0x20

	public GlobalUiSoundUpdater(GlobalUISoundsViewDescription soundsDescription, GlobalUISoundModel uiSoundModel, GameObject uiEventObject, IRegisterDisposable registerDisposable) { }

	private void Init() { }

	private void PlaySound(GlobalUISoundType uiSoundType) { }

	public override void Update() { }

}

