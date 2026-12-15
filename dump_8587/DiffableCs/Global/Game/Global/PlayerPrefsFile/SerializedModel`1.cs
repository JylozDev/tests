namespace Game.Global.PlayerPrefsFile;

public abstract class SerializedModel : ISerializedModel
{
	private static readonly ReadValueSerializer _readValueSerializer; //Field offset: 0x0
	private readonly ReplicationClock _replicationClock; //Field offset: 0x0
	protected readonly TData _data; //Field offset: 0x0
	private readonly IDataObserver _observer; //Field offset: 0x0
	private bool _initialized; //Field offset: 0x0
	private bool _isDirty; //Field offset: 0x0

	private override string Game.Global.PlayerPrefsFile.ISerializedModel.DebugName
	{
		private get { } //Length: 53
	}

	private override bool Game.Global.PlayerPrefsFile.ISerializedModel.IsDirty
	{
		private get { } //Length: 94
		private set { } //Length: 262
	}

	public override bool IsInitialized
	{
		 get { } //Length: 5
	}

	private static SerializedModel`1() { }

	protected SerializedModel`1(Func<TData> dataFactory) { }

	private override bool Game.Global.PlayerPrefsFile.ISerializedModel.Deserialize(IValue value) { }

	private override string Game.Global.PlayerPrefsFile.ISerializedModel.get_DebugName() { }

	private override bool Game.Global.PlayerPrefsFile.ISerializedModel.get_IsDirty() { }

	private override IValue Game.Global.PlayerPrefsFile.ISerializedModel.Serialize() { }

	private override void Game.Global.PlayerPrefsFile.ISerializedModel.set_IsDirty(bool value) { }

	public override bool get_IsInitialized() { }

	private void MarkDirty() { }

	public override void SetInitialized() { }

}

