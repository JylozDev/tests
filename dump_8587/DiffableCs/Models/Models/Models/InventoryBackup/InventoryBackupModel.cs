namespace Models.Models.InventoryBackup;

public class InventoryBackupModel
{
	private readonly InventoryItemsData _data; //Field offset: 0x10
	private readonly IReplicateDataSerializer _dataSerializer; //Field offset: 0x18
	[CompilerGenerated]
	private bool <HasBackup>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IInventoryModel <InventoryModel>k__BackingField; //Field offset: 0x28

	public private bool HasBackup
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public IInventoryModel InventoryModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InventoryBackupModel(BattleCharacterConfig config) { }

	[CompilerGenerated]
	public bool get_HasBackup() { }

	[CompilerGenerated]
	public IInventoryModel get_InventoryModel() { }

	public Byte[] GetData() { }

	public void Set(Byte[] data) { }

	[CompilerGenerated]
	private void set_HasBackup(bool value) { }

	public void Unset() { }

}

