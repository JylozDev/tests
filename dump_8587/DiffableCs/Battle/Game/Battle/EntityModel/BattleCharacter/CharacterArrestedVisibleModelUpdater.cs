namespace Game.Battle.EntityModel.BattleCharacter;

public class CharacterArrestedVisibleModelUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public CharacterArrestedVisibleModelUpdater <>4__this; //Field offset: 0x10
		public CharacterClientModel characterClientModel; //Field offset: 0x18

		public <>c__DisplayClass4_0() { }

		internal void <.ctor>b__0() { }

	}

	private readonly CharacterClientModel _characterClientModel; //Field offset: 0x10
	private readonly ArrestTargetModel _arrestTargetModel; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20
	private bool _isHidden; //Field offset: 0x28

	public CharacterArrestedVisibleModelUpdater(CharacterClientModel characterClientModel, ArrestTargetModel arrestTargetModel, INow now, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

