namespace Game.Battle.Laptop;

public class LaptopDirtyCashCountModelUpdater : IUpdater
{
	[CompilerGenerated]
	private struct <TrySendMessage>d__16 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public LaptopDirtyCashCountModelUpdater <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const float _cooldownTime = 2; //Field offset: 0x0
	private readonly BattleModel _battleModel; //Field offset: 0x10
	private readonly int _traderEntityId; //Field offset: 0x18
	private readonly LaptopDialogModel _dialogModel; //Field offset: 0x20
	private readonly BattleCharacterModel _battleCharacterModel; //Field offset: 0x28
	private readonly DirtyCashModel _dirtyCashModel; //Field offset: 0x30
	private readonly LaptopViewDescriptions _laptopViewDescriptions; //Field offset: 0x38
	private readonly IRoomConnection _roomConnection; //Field offset: 0x40
	private readonly INow _now; //Field offset: 0x48
	private bool _isDisposed; //Field offset: 0x50
	private bool _isLoading; //Field offset: 0x51
	private float _tsToUpdate; //Field offset: 0x54
	private bool _isVendorTreeOpened; //Field offset: 0x58

	public LaptopDirtyCashCountModelUpdater(BattleModel battleModel, LaptopDialogModel dialogModel, BattleCharacterModel battleCharacterModel, LaptopViewDescriptions laptopViewDescriptions, IRoomConnection roomConnection, IRegisterDisposable disposable) { }

	[CompilerGenerated]
	private void <.ctor>b__13_0() { }

	[AsyncStateMachine(typeof(<TrySendMessage>d__16))]
	private void TrySendMessage() { }

	public override void Update() { }

	private void UpdateSourceAmount() { }

}

