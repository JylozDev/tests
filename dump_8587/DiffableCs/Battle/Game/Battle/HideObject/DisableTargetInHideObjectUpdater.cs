namespace Game.Battle.HideObject;

public class DisableTargetInHideObjectUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public DisableTargetInHideObjectUpdater <>4__this; //Field offset: 0x10
		public TargetModel targetModel; //Field offset: 0x18

		public <>c__DisplayClass3_0() { }

		internal void <.ctor>b__0() { }

	}

	private readonly CharacterHideObjectStateModel _hideObjectStateModel; //Field offset: 0x10
	private readonly TargetModel _targetModel; //Field offset: 0x18
	private bool _isHidden; //Field offset: 0x20

	public DisableTargetInHideObjectUpdater(CharacterHideObjectStateModel hideObjectStateModel, TargetModel targetModel, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

