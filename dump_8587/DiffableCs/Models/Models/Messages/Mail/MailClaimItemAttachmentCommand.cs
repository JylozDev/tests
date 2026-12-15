namespace Models.Messages.Mail;

[IsReadOnly]
public struct MailClaimItemAttachmentCommand
{
	[CompilerGenerated]
	private readonly bool <IsCash>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly int <ItemIndex>k__BackingField; //Field offset: 0x4
	[CompilerGenerated]
	private readonly InventoryTakeCommandTypeDescription <Type>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private readonly int <SlotIndex>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <Count>k__BackingField; //Field offset: 0x14

	public int Count
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public bool IsCash
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int ItemIndex
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int SlotIndex
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public InventoryTakeCommandTypeDescription Type
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public MailClaimItemAttachmentCommand(bool isCash, int itemIndex, InventoryTakeCommandTypeDescription type, int slotIndex, int count) { }

	[CompilerGenerated]
	public int get_Count() { }

	[CompilerGenerated]
	public bool get_IsCash() { }

	[CompilerGenerated]
	public int get_ItemIndex() { }

	[CompilerGenerated]
	public int get_SlotIndex() { }

	[CompilerGenerated]
	public InventoryTakeCommandTypeDescription get_Type() { }

}

