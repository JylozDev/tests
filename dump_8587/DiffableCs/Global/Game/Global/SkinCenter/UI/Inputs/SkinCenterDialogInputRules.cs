namespace Game.Global.SkinCenter.UI.Inputs;

public class SkinCenterDialogInputRules
{
	[CompilerGenerated]
	private struct <OnShowMaskToggle>d__12 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public SkinCenterDialogInputRules <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x10
	private readonly GlobalModel _globalModel; //Field offset: 0x18
	private readonly IRoomConnection _connection; //Field offset: 0x20
	private readonly ICustomizationModel _customizationModel; //Field offset: 0x28
	private readonly SkinCenterSceneModel _skinCenterSceneModel; //Field offset: 0x30
	private bool _isInProgress; //Field offset: 0x38

	public SkinCenterDialogInputRules(SkinCenterDialogModel dialogModel, GlobalModel globalModel, IRoomConnection connection, ICustomizationModel customizationModel) { }

	private string GetItemSkinId() { }

	public void OnArrowLeft() { }

	public void OnArrowRight() { }

	public void OnBack() { }

	public void OnBuyFor() { }

	public void OnClose() { }

	public void OnItemBeganHover(ISkinCenterHoverContext itemContext) { }

	public void OnItemClicked(ISkinCenterSelectableContext itemContext) { }

	public void OnPrimaryColorClicked() { }

	public void OnSecondaryColorClicked() { }

	public void OnSexSwitch() { }

	[AsyncStateMachine(typeof(<OnShowMaskToggle>d__12))]
	public void OnShowMaskToggle() { }

	public void OnTabClicked(SkinCenterTab tab) { }

	public void OnTertiaryColorClicked() { }

	public void OnToReputation() { }

}

