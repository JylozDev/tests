namespace Game.Global.Tattoo.Dialog;

public class TattooUnlockDialogUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		public TattooUnlockDialogUpdater <>4__this; //Field offset: 0x10
		public InputHandlersManager inputHandlersManager; //Field offset: 0x18
		public IDisposableContent<TattooUnlockDialogView> content; //Field offset: 0x20
		public TattooUnlockDialogInputHandler inputHandler; //Field offset: 0x28

		public <>c__DisplayClass6_0() { }

		internal void <.ctor>b__0() { }

	}

	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly SkinCenterModel _skinCenterModel; //Field offset: 0x18
	private readonly TattooUnlockDialogModel _dialogModel; //Field offset: 0x20
	private readonly IImprisonmentYearsReadonlyModel _imprisonmentYearsModel; //Field offset: 0x28
	private readonly TattooUnlockDialogView _view; //Field offset: 0x30
	private readonly IUpdater _updaters; //Field offset: 0x38

	public TattooUnlockDialogUpdater(GlobalModel globalModel, BattleCharacterModel playerServerModel, IRoomConnection roomConnection, GlobalScreenContent globalScreenContent, SceneContent<TattooUnlockSceneView> tattooUnlockScene, SkinCenterModel skinCenterModel, Transform canvasParent, InputHandlersManager inputHandlersManager, InputActions inputActions, IImprisonmentYearsReadonlyModel claimedImprisonmentYearsModel, IImprisonmentYearsReadonlyModel imprisonmentYearsModel, IRegisterDisposable disposable) { }

	private void Close() { }

	private void ReinitializeModel() { }

	public override void Update() { }

	private void UpdateNextAward() { }

	private void UpdateOwnerAward() { }

}

