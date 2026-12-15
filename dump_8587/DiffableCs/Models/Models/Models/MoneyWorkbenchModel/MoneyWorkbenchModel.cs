namespace Models.Models.MoneyWorkbenchModel;

public class MoneyWorkbenchModel : IMoneyWorkbenchModel
{
	private readonly MoneyWorkbenchData _data; //Field offset: 0x10
	private readonly IPrimitiveData<Boolean> _isLaunderingCableBroken; //Field offset: 0x18
	[CompilerGenerated]
	private readonly DescriptionModel<LocationMoneyWorkbenchDescription> <DescriptionModel>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly MoneyWorkbenchDestroyModel <DestroyModel>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly MoneyWorkbenchInitializeModel <InitializeModel>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly MoneyWorkbenchUpgradesModel <UpgradesModel>k__BackingField; //Field offset: 0x38

	public override int CleanAmount
	{
		 get { } //Length: 79
	}

	public override DescriptionModel<LocationMoneyWorkbenchDescription> DescriptionModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override MoneyWorkbenchDestroyModel DestroyModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override int DirtyAmount
	{
		 get { } //Length: 79
	}

	public override bool HasPoopPile
	{
		 get { } //Length: 83
	}

	public override MoneyWorkbenchInitializeModel InitializeModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override bool IsLaunderingActive
	{
		 get { } //Length: 79
	}

	public override bool IsLaunderingCableBroken
	{
		 get { } //Length: 70
	}

	public override long LastTickTs
	{
		 get { } //Length: 79
	}

	public override int PoopPileCount
	{
		 get { } //Length: 77
	}

	public override MoneyWorkbenchUpgradesModel UpgradesModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public MoneyWorkbenchModel(MoneyWorkbenchData data, IPrimitiveData<Boolean> isLaunderingCableBroken) { }

	public override bool CheckTakeDirty() { }

	public override void Clear() { }

	public override void ClearPoopPile() { }

	public override int get_CleanAmount() { }

	[CompilerGenerated]
	public override DescriptionModel<LocationMoneyWorkbenchDescription> get_DescriptionModel() { }

	[CompilerGenerated]
	public override MoneyWorkbenchDestroyModel get_DestroyModel() { }

	public override int get_DirtyAmount() { }

	public override bool get_HasPoopPile() { }

	[CompilerGenerated]
	public override MoneyWorkbenchInitializeModel get_InitializeModel() { }

	public override bool get_IsLaunderingActive() { }

	public override bool get_IsLaunderingCableBroken() { }

	public override long get_LastTickTs() { }

	public override int get_PoopPileCount() { }

	[CompilerGenerated]
	public override MoneyWorkbenchUpgradesModel get_UpgradesModel() { }

	public override bool HasPooped(long publicId) { }

	public override void Poop(long publicId) { }

	public override void Set(int dirtyAmount, int cleanAmount, long lastTickTs) { }

	public override void StartLaundering(long now) { }

	public override void StopLaundering(int dirtyAmount, int cleanAmount, long lastTickTs) { }

	public override void TakeDirty(int amount) { }

}

