namespace Models.Data.Settlement.MoneyWorkbench;

public class MoneyWorkbenchData : CompositeData
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<PublicIdData> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal PublicIdData <.ctor>b__0_0() { }

	}

	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <DirtyAmount>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <CleanAmount>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <LastTickTs>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsLaunderingActive>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly MoneyWorkbenchUpgradesData <Upgrades>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly ListData<PublicIdData> <PoopPilePlacers>k__BackingField; //Field offset: 0x48

	public IPrimitiveData<Int32> CleanAmount
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int32> DirtyAmount
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> IsLaunderingActive
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> LastTickTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ListData<PublicIdData> PoopPilePlacers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public MoneyWorkbenchUpgradesData Upgrades
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public MoneyWorkbenchData() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_CleanAmount() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_DirtyAmount() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsLaunderingActive() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_LastTickTs() { }

	[CompilerGenerated]
	public ListData<PublicIdData> get_PoopPilePlacers() { }

	[CompilerGenerated]
	public MoneyWorkbenchUpgradesData get_Upgrades() { }

}

