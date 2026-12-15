namespace Game.Battle.Inventory;

public class KeyboardMouseTakeAllButtonDisableUpdater : UpdaterPoolItem, IUpdater
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal bool <.cctor>b__12_0() { }

	}

	private static readonly Func<Boolean> _emptyFunc; //Field offset: 0x0
	private BusySlotsModel _busySlotsModel; //Field offset: 0x20
	private HoldPointerButtonView _takeAllButton; //Field offset: 0x28
	private IRevealContainerModel _revealContainerModel; //Field offset: 0x30
	private CompositeButtonView _takeAllCompositeButton; //Field offset: 0x38
	private Func<Boolean> _isCorrectTab; //Field offset: 0x40
	private bool _isEnabled; //Field offset: 0x48

	private static KeyboardMouseTakeAllButtonDisableUpdater() { }

	public KeyboardMouseTakeAllButtonDisableUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public KeyboardMouseTakeAllButtonDisableUpdater Init(BusySlotsModel busySlotsModel, HoldPointerButtonView takeAllButton, IRevealContainerModel revealContainerModel, CompositeButtonView takeAllCompositeButton, Func<Boolean> isCorrectTab) { }

	protected virtual void OnUpdate() { }

	private void SetEnabled(bool isEnabled) { }

}

