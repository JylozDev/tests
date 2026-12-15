namespace Game.Global.SkinCenter.UI.Models;

public class SkinCenterShopPacksModel
{
	[CompilerGenerated]
	private FeaturedPackModel <FeaturedPack>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private long <FeaturedChangeTs>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly List<SetPackModel> <SetPacks>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly List<ShopPackDescription> <Packs>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private ShopPackDescription <SelectedPack>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly InputModel <CosmeticTooltipInput>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private bool <IsLoading>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private int <LoadVersion>k__BackingField; //Field offset: 0x44

	public InputModel CosmeticTooltipInput
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long FeaturedChangeTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public FeaturedPackModel FeaturedPack
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public private bool IsLoading
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private int LoadVersion
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public List<ShopPackDescription> Packs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ShopPackDescription SelectedPack
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public List<SetPackModel> SetPacks
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SkinCenterShopPacksModel() { }

	public bool Contains(ShopPackDescription pack) { }

	[CompilerGenerated]
	public InputModel get_CosmeticTooltipInput() { }

	[CompilerGenerated]
	public long get_FeaturedChangeTs() { }

	[CompilerGenerated]
	public FeaturedPackModel get_FeaturedPack() { }

	[CompilerGenerated]
	public bool get_IsLoading() { }

	[CompilerGenerated]
	public int get_LoadVersion() { }

	[CompilerGenerated]
	public List<ShopPackDescription> get_Packs() { }

	[CompilerGenerated]
	public ShopPackDescription get_SelectedPack() { }

	[CompilerGenerated]
	public List<SetPackModel> get_SetPacks() { }

	public void ReloadData() { }

	public void RemoveExpired(long now) { }

	[CompilerGenerated]
	public void set_FeaturedChangeTs(long value) { }

	[CompilerGenerated]
	public void set_FeaturedPack(FeaturedPackModel value) { }

	[CompilerGenerated]
	private void set_IsLoading(bool value) { }

	[CompilerGenerated]
	private void set_LoadVersion(int value) { }

	[CompilerGenerated]
	public void set_SelectedPack(ShopPackDescription value) { }

	public void SetLoaded() { }

}

