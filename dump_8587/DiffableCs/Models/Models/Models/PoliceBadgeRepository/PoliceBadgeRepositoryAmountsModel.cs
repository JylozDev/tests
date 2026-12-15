namespace Models.Models.PoliceBadgeRepository;

[DefaultMember("Item")]
public class PoliceBadgeRepositoryAmountsModel
{
	private readonly Dictionary<PoliceBadgeDescription, IPrimitiveModel`1<Int32>> _models; //Field offset: 0x10

	public IPrimitiveModel<Int32> Item
	{
		 get { } //Length: 83
	}

	public PoliceBadgeRepositoryAmountsModel(IReferenceMapData<PoliceBadgeDescription, IPrimitiveData`1<Int32>> policeBadgesData) { }

	public IPrimitiveModel<Int32> get_Item(PoliceBadgeDescription description) { }

	public void Reset() { }

}

