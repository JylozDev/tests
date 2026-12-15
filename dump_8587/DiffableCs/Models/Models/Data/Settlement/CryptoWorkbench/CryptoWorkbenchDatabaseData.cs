namespace Models.Data.Settlement.CryptoWorkbench;

public class CryptoWorkbenchDatabaseData : CompositeData
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<CryptoWorkbenchVideoCardSlotDescription, CryptoWorkbenchVideoCardData> <>9__0_0; //Field offset: 0x8
		public static Func<CryptoWorkbenchEfficiencyUpgradeSlotDescription, IPrimitiveData`1<CryptoWorkbenchEfficiencyUpgradeDescription>> <>9__0_1; //Field offset: 0x10
		public static Func<CryptoWorkbenchSpeedupUpgradeSlotDescription, IPrimitiveData`1<CryptoWorkbenchSpeedupUpgradeDescription>> <>9__0_2; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal CryptoWorkbenchVideoCardData <.ctor>b__0_0(CryptoWorkbenchVideoCardSlotDescription _) { }

		internal IPrimitiveData<CryptoWorkbenchEfficiencyUpgradeDescription> <.ctor>b__0_1(CryptoWorkbenchEfficiencyUpgradeSlotDescription _) { }

		internal IPrimitiveData<CryptoWorkbenchSpeedupUpgradeDescription> <.ctor>b__0_2(CryptoWorkbenchSpeedupUpgradeSlotDescription _) { }

	}

	[CompilerGenerated]
	private readonly IPrimitiveData<CryptoWorkbenchDescription> <Description>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <OutputCountData>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly ReferenceMapData<CryptoWorkbenchVideoCardSlotDescription, CryptoWorkbenchVideoCardData> <VideoCardsData>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly ReferenceMapData<CryptoWorkbenchEfficiencyUpgradeSlotDescription, IPrimitiveData`1<CryptoWorkbenchEfficiencyUpgradeDescription>> <EfficiencyUpgrades>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly ReferenceMapData<CryptoWorkbenchSpeedupUpgradeSlotDescription, IPrimitiveData`1<CryptoWorkbenchSpeedupUpgradeDescription>> <SpeedupUpgrades>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <LastUpdateTs>k__BackingField; //Field offset: 0x48

	public IPrimitiveData<CryptoWorkbenchDescription> Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceMapData<CryptoWorkbenchEfficiencyUpgradeSlotDescription, IPrimitiveData`1<CryptoWorkbenchEfficiencyUpgradeDescription>> EfficiencyUpgrades
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> LastUpdateTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int32> OutputCountData
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceMapData<CryptoWorkbenchSpeedupUpgradeSlotDescription, IPrimitiveData`1<CryptoWorkbenchSpeedupUpgradeDescription>> SpeedupUpgrades
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceMapData<CryptoWorkbenchVideoCardSlotDescription, CryptoWorkbenchVideoCardData> VideoCardsData
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CryptoWorkbenchDatabaseData() { }

	public CryptoWorkbenchDatabaseData(CryptoWorkbenchDatabaseData data) { }

	[CompilerGenerated]
	public IPrimitiveData<CryptoWorkbenchDescription> get_Description() { }

	[CompilerGenerated]
	public ReferenceMapData<CryptoWorkbenchEfficiencyUpgradeSlotDescription, IPrimitiveData`1<CryptoWorkbenchEfficiencyUpgradeDescription>> get_EfficiencyUpgrades() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_LastUpdateTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_OutputCountData() { }

	[CompilerGenerated]
	public ReferenceMapData<CryptoWorkbenchSpeedupUpgradeSlotDescription, IPrimitiveData`1<CryptoWorkbenchSpeedupUpgradeDescription>> get_SpeedupUpgrades() { }

	[CompilerGenerated]
	public ReferenceMapData<CryptoWorkbenchVideoCardSlotDescription, CryptoWorkbenchVideoCardData> get_VideoCardsData() { }

}

