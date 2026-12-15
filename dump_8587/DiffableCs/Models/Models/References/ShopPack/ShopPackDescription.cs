namespace Models.References.ShopPack;

[BinarySerializable]
public class ShopPackDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly IReadOnlyList<ShopPackItemDescription> <Contents>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <CryptoCoinsPrice>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly long <AvailabilityStartTs>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly long <AvailabilityEndTs>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly bool <IsPermanent>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly bool <IsHidden>k__BackingField; //Field offset: 0x41

	public long AvailabilityEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long AvailabilityStartTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<ShopPackItemDescription> Contents
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int CryptoCoinsPrice
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public bool HasIndividualTimer
	{
		 get { } //Length: 9
	}

	public bool HasPrice
	{
		 get { } //Length: 8
	}

	public bool IsHidden
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsPermanent
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ShopPackDescription(string id, int index, IReadOnlyList<ShopPackItemDescription> contents, int cryptoCoinsPrice, long availabilityStartTs, long availabilityEndTs, bool isPermanent, bool isHidden) { }

	[CompilerGenerated]
	public long get_AvailabilityEndTs() { }

	[CompilerGenerated]
	public long get_AvailabilityStartTs() { }

	[CompilerGenerated]
	public IReadOnlyList<ShopPackItemDescription> get_Contents() { }

	[CompilerGenerated]
	public int get_CryptoCoinsPrice() { }

	public bool get_HasIndividualTimer() { }

	public bool get_HasPrice() { }

	[CompilerGenerated]
	public bool get_IsHidden() { }

	[CompilerGenerated]
	public bool get_IsPermanent() { }

	public bool IsAvailableByTimer(long now) { }

}

