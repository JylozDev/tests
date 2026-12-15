namespace Models.Messages.VendorTree;

public class UnlockVendorTreeNodeMessage : Message
{
	private readonly IPrimitiveData<VendorTreeNodeDescription> _node; //Field offset: 0x20

	public VendorTreeNodeDescription Node
	{
		 get { } //Length: 181
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public UnlockVendorTreeNodeMessage(VendorTreeNodeDescription node) { }

	public UnlockVendorTreeNodeMessage() { }

	public VendorTreeNodeDescription get_Node() { }

	public virtual string get_Type() { }

}

