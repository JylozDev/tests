namespace Models.Models.RobberAuthority;

public class RobberAuthorityModel
{
	private readonly IPrimitiveData<Int32> _points; //Field offset: 0x10
	private readonly int _maxPoints; //Field offset: 0x18
	[CompilerGenerated]
	private long <AuthorityLevelUpTs>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private int <AnalyticsPointsExceptSales>k__BackingField; //Field offset: 0x28

	public int AnalyticsPointsExceptSales
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public long AuthorityLevelUpTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public RobberAuthorityLevelDescription Level
	{
		 get { } //Length: 299
	}

	public int Points
	{
		 get { } //Length: 70
		 set { } //Length: 187
	}

	public RobberAuthorityModel(IPrimitiveData<Int32> points) { }

	[CompilerGenerated]
	public int get_AnalyticsPointsExceptSales() { }

	[CompilerGenerated]
	public long get_AuthorityLevelUpTs() { }

	public RobberAuthorityLevelDescription get_Level() { }

	public int get_Points() { }

	[CompilerGenerated]
	public void set_AnalyticsPointsExceptSales(int value) { }

	[CompilerGenerated]
	public void set_AuthorityLevelUpTs(long value) { }

	public void set_Points(int value) { }

}

