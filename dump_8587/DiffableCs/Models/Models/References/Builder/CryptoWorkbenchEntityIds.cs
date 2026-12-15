namespace Models.References.Builder;

public class CryptoWorkbenchEntityIds : IEquatable<CryptoWorkbenchEntityIds>
{
	[CompilerGenerated]
	private readonly int <PublicModelEntityId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <PrivateModelEntityId>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<CryptoWorkbenchVideoCardSlotDescription, Int32> <VideoCardSlotsEntityIds>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<CryptoWorkbenchEfficiencyUpgradeSlotDescription, Int32> <CoolingSlotsEntityIds>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<CryptoWorkbenchSpeedupUpgradeSlotDescription, Int32> <SpeedupSlotsEntityIds>k__BackingField; //Field offset: 0x28

	public IReadOnlyDictionary<CryptoWorkbenchEfficiencyUpgradeSlotDescription, Int32> CoolingSlotsEntityIds
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[CompilerGenerated]
	[Nullable(1)]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public int PrivateModelEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int PublicModelEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 95
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public IReadOnlyDictionary<CryptoWorkbenchSpeedupUpgradeSlotDescription, Int32> SpeedupSlotsEntityIds
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IReadOnlyDictionary<CryptoWorkbenchVideoCardSlotDescription, Int32> VideoCardSlotsEntityIds
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public CryptoWorkbenchEntityIds(int PublicModelEntityId, int PrivateModelEntityId, IReadOnlyDictionary<CryptoWorkbenchVideoCardSlotDescription, Int32> VideoCardSlotsEntityIds, IReadOnlyDictionary<CryptoWorkbenchEfficiencyUpgradeSlotDescription, Int32> CoolingSlotsEntityIds, IReadOnlyDictionary<CryptoWorkbenchSpeedupUpgradeSlotDescription, Int32> SpeedupSlotsEntityIds) { }

	[CompilerGenerated]
	protected CryptoWorkbenchEntityIds(CryptoWorkbenchEntityIds original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override CryptoWorkbenchEntityIds <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out int PublicModelEntityId, out int PrivateModelEntityId, out IReadOnlyDictionary<CryptoWorkbenchVideoCardSlotDescription, Int32>& VideoCardSlotsEntityIds, out IReadOnlyDictionary<CryptoWorkbenchEfficiencyUpgradeSlotDescription, Int32>& CoolingSlotsEntityIds, out IReadOnlyDictionary<CryptoWorkbenchSpeedupUpgradeSlotDescription, Int32>& SpeedupSlotsEntityIds) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(CryptoWorkbenchEntityIds other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	public IReadOnlyDictionary<CryptoWorkbenchEfficiencyUpgradeSlotDescription, Int32> get_CoolingSlotsEntityIds() { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public int get_PrivateModelEntityId() { }

	[CompilerGenerated]
	public int get_PublicModelEntityId() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<CryptoWorkbenchSpeedupUpgradeSlotDescription, Int32> get_SpeedupSlotsEntityIds() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<CryptoWorkbenchVideoCardSlotDescription, Int32> get_VideoCardSlotsEntityIds() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(CryptoWorkbenchEntityIds left, CryptoWorkbenchEntityIds right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(CryptoWorkbenchEntityIds left, CryptoWorkbenchEntityIds right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_CoolingSlotsEntityIds(IReadOnlyDictionary<CryptoWorkbenchEfficiencyUpgradeSlotDescription, Int32> value) { }

	[CompilerGenerated]
	public void set_PrivateModelEntityId(int value) { }

	[CompilerGenerated]
	public void set_PublicModelEntityId(int value) { }

	[CompilerGenerated]
	public void set_SpeedupSlotsEntityIds(IReadOnlyDictionary<CryptoWorkbenchSpeedupUpgradeSlotDescription, Int32> value) { }

	[CompilerGenerated]
	public void set_VideoCardSlotsEntityIds(IReadOnlyDictionary<CryptoWorkbenchVideoCardSlotDescription, Int32> value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

