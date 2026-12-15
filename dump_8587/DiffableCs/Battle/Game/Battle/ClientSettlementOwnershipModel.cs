namespace Game.Battle;

public class ClientSettlementOwnershipModel : ISettlementOwnershipModel
{
	private readonly GlobalModel _globalModel; //Field offset: 0x10

	public ClientSettlementOwnershipModel(GlobalModel globalModel) { }

	public override bool IsSettlementOwner(long publicId) { }

}

