namespace Models.Models.ClanBattleBets;

[DefaultMember("Item")]
public class ClanBattleBetsModel : IEnumerable<ClanBattleBetModel`1<T>>, IEnumerable
{
	private readonly Dictionary<T, ClanBattleBetModel`1<T>> _models; //Field offset: 0x0

	public ClanBattleBetModel<T> Item
	{
		 get { } //Length: 45
	}

	public ClanBattleBetsModel`1(ReadOnlyEnum<T> enum, IReferenceMapData<T, ClanBattleBetData> data) { }

	public ClanBattleBetModel<T> get_Item(T description) { }

	public override IEnumerator<ClanBattleBetModel`1<T>> GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

