namespace ClientCore.DataModel;

public class DataModel : IDataModel
{
	private readonly IReadBinarySerializer _fromSerializer; //Field offset: 0x10
	private readonly IReadBinarySerializer _updateSerializer; //Field offset: 0x18
	private readonly bool _isSimulatedData; //Field offset: 0x20
	private readonly DataTickModel _dataTickModel; //Field offset: 0x28
	private bool _isUpdatedAfterLastBackup; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IData <Data>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IDataBackups <DataBackups>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private bool <IsPredictable>k__BackingField; //Field offset: 0x48

	public override IData Data
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override IDataBackups DataBackups
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override IDataTickModel DataTickModel
	{
		 get { } //Length: 5
	}

	public private override bool IsPredictable
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public override bool IsSimulated
	{
		 get { } //Length: 17
	}

	public DataModel(IData data, IReadBinarySerializer fromSerializer, IReadBinarySerializer updateSerializer, IWriteBinarySerializer writeSerializer, IPooledBinaryWriteStream writeStream, bool isPredictable) { }

	public override void Clear() { }

	public override void From(IBinaryReadStream stream, long tickIndex) { }

	[CompilerGenerated]
	public override IData get_Data() { }

	[CompilerGenerated]
	public override IDataBackups get_DataBackups() { }

	public override IDataTickModel get_DataTickModel() { }

	[CompilerGenerated]
	public override bool get_IsPredictable() { }

	public override bool get_IsSimulated() { }

	public override void Revert(long tickIndex) { }

	[CompilerGenerated]
	private void set_IsPredictable(bool value) { }

	public override void SetPredictable(bool value) { }

	public override void Update(IBinaryReadStream stream, bool hasUpdate, long fromTickIndex, long toTickIndex, bool forceRevert = false) { }

	public override void UpdateBackups(long newBackupTickIndex, long oldBackupTickIndex) { }

}

