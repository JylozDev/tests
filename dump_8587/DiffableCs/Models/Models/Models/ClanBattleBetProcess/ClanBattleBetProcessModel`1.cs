namespace Models.Models.ClanBattleBetProcess;

public class ClanBattleBetProcessModel
{
	private readonly IPrimitiveData<Boolean> _isAdding; //Field offset: 0x0
	private readonly IPrimitiveData<T> _item; //Field offset: 0x0
	private readonly IPrimitiveData<Int32> _periodIndex; //Field offset: 0x0
	private readonly IPrimitiveData<Int32> _amount; //Field offset: 0x0
	private readonly IPrimitiveData<String> _memberName; //Field offset: 0x0
	private readonly IPrimitiveData<Int64> _memberPublicId; //Field offset: 0x0
	private readonly IPrimitiveData<ClanRankDescription> _memberClanRank; //Field offset: 0x0
	[CompilerGenerated]
	private bool <IsRequesting>k__BackingField; //Field offset: 0x0

	public int Amount
	{
		 get { } //Length: 70
	}

	public bool IsActive
	{
		 get { } //Length: 92
	}

	public bool IsAdding
	{
		 get { } //Length: 201
	}

	public bool IsRemoving
	{
		 get { } //Length: 330
	}

	public bool IsRequesting
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public T Item
	{
		 get { } //Length: 70
	}

	public ClanRankDescription MemberClanRank
	{
		 get { } //Length: 70
	}

	public string MemberName
	{
		 get { } //Length: 70
	}

	public long MemberPublicId
	{
		 get { } //Length: 70
	}

	public int PeriodIndex
	{
		 get { } //Length: 70
	}

	public ClanBattleBetProcessModel`1(IPrimitiveData<Boolean> isAdding, IPrimitiveData<T> item, IPrimitiveData<Int32> periodIndex, IPrimitiveData<Int32> amount, IPrimitiveData<String> memberName, IPrimitiveData<Int64> memberPublicId, IPrimitiveData<ClanRankDescription> memberClanRank) { }

	public int get_Amount() { }

	public bool get_IsActive() { }

	public bool get_IsAdding() { }

	public bool get_IsRemoving() { }

	[CompilerGenerated]
	public bool get_IsRequesting() { }

	public T get_Item() { }

	public ClanRankDescription get_MemberClanRank() { }

	public string get_MemberName() { }

	public long get_MemberPublicId() { }

	public int get_PeriodIndex() { }

	private void Set(bool isAdding, T item, int periodIndex, int amount, string memberName, long memberPublicId, ClanRankDescription memberClanRank) { }

	[CompilerGenerated]
	public void set_IsRequesting(bool value) { }

	public void SetAdding(T item, int periodIndex, int amount, string memberName, long memberPublicId, ClanRankDescription memberClanRank) { }

	public void SetRemoving(T item, string memberName, long memberPublicId, ClanRankDescription memberClanRank) { }

	public void Unset() { }

}

