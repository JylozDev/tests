namespace Models.Messages.Mail;

public class MailClaimItemAttachmentCommandData : CompositeData
{
	private readonly IPrimitiveData<Boolean> _isCash; //Field offset: 0x20
	private readonly IPrimitiveData<Int32> _itemIndex; //Field offset: 0x28
	private readonly IPrimitiveData<InventoryTakeCommandTypeDescription> _type; //Field offset: 0x30
	private readonly IPrimitiveData<Int32> _slotIndex; //Field offset: 0x38
	private readonly IPrimitiveData<Int32> _count; //Field offset: 0x40

	public MailClaimItemAttachmentCommandData() { }

	public MailClaimItemAttachmentCommand Get() { }

	public void Set(MailClaimItemAttachmentCommand command) { }

}

