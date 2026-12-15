namespace Models.Models.ClanLogs;

public class ClanLogsModel
{
	private readonly IPrimitiveData<ClanLogSlotDescription> _lastLogsSlot; //Field offset: 0x10
	private readonly Dictionary<ClanLogSlotDescription, ClanLogModel> _logModels; //Field offset: 0x18
	private readonly IPooledBinaryWriteStream _writeStream; //Field offset: 0x20
	private readonly ClanLogSerializer _clanLogSerializer; //Field offset: 0x28

	public ClanLogSlotDescription LastLogSlot
	{
		 get { } //Length: 70
	}

	public IReadOnlyDictionary<ClanLogSlotDescription, ClanLogModel> LogModels
	{
		 get { } //Length: 5
	}

	public ClanLogsModel(ReferenceMapData<ClanLogSlotDescription, ByteArrayData> logs, IPrimitiveData<ClanLogSlotDescription> lastLogsSlot) { }

	public void Add(ClanLogValue value) { }

	public ClanLogSlotDescription get_LastLogSlot() { }

	public IReadOnlyDictionary<ClanLogSlotDescription, ClanLogModel> get_LogModels() { }

	private void NextSlot() { }

	public void Unset() { }

}

