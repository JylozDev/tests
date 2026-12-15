namespace Models.Models.MoneyWorkbenchModel;

public interface IMoneyWorkbenchModel
{

	public int CleanAmount
	{
		 get { } //Length: 0
	}

	public DescriptionModel<LocationMoneyWorkbenchDescription> DescriptionModel
	{
		 get { } //Length: 0
	}

	public MoneyWorkbenchDestroyModel DestroyModel
	{
		 get { } //Length: 0
	}

	public int DirtyAmount
	{
		 get { } //Length: 0
	}

	public bool HasPoopPile
	{
		 get { } //Length: 0
	}

	public MoneyWorkbenchInitializeModel InitializeModel
	{
		 get { } //Length: 0
	}

	public bool IsLaunderingActive
	{
		 get { } //Length: 0
	}

	public bool IsLaunderingCableBroken
	{
		 get { } //Length: 0
	}

	public long LastTickTs
	{
		 get { } //Length: 0
	}

	public int PoopPileCount
	{
		 get { } //Length: 0
	}

	public MoneyWorkbenchUpgradesModel UpgradesModel
	{
		 get { } //Length: 0
	}

	public bool CheckTakeDirty() { }

	public void Clear() { }

	public void ClearPoopPile() { }

	public int get_CleanAmount() { }

	public DescriptionModel<LocationMoneyWorkbenchDescription> get_DescriptionModel() { }

	public MoneyWorkbenchDestroyModel get_DestroyModel() { }

	public int get_DirtyAmount() { }

	public bool get_HasPoopPile() { }

	public MoneyWorkbenchInitializeModel get_InitializeModel() { }

	public bool get_IsLaunderingActive() { }

	public bool get_IsLaunderingCableBroken() { }

	public long get_LastTickTs() { }

	public int get_PoopPileCount() { }

	public MoneyWorkbenchUpgradesModel get_UpgradesModel() { }

	public bool HasPooped(long publicId) { }

	public void Poop(long publicId) { }

	public void Set(int dirtyAmount, int cleanAmount, long lastTickTs) { }

	public void StartLaundering(long now) { }

	public void StopLaundering(int dirtyAmount, int cleanAmount, long lastTickTs) { }

	public void TakeDirty(int amount) { }

}

