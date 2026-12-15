namespace Game.Global.SkinCenter.UI.Models;

public class SkinCenterShopPackPreviewModel : ITemporaryIdentified, IIdentified
{
	[IsReadOnly]
	private struct ItemData
	{
		public readonly SkinCenterTab ItemTab; //Field offset: 0x0
		public readonly ITemporaryIdentified OwnershipModel; //Field offset: 0x8

		public ItemData(SkinCenterTab itemTab, ITemporaryIdentified ownershipModel) { }

	}

	private readonly Dictionary<String, ItemData> _items; //Field offset: 0x10
	private readonly Dictionary<CharacterTabDescription, String> _wornItems; //Field offset: 0x18
	private readonly Dictionary<String, CharacterTabDescription> _oppositeSexItems; //Field offset: 0x20
	private string _id; //Field offset: 0x28
	[CompilerGenerated]
	private string <RequestedId>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private string <LastCanApplyId>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private CharacterSexDescription <Sex>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private bool <IsTimerOver>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private bool <IsPackOwned>k__BackingField; //Field offset: 0x49
	[CompilerGenerated]
	private bool <IsRevealShineRequested>k__BackingField; //Field offset: 0x4A
	[CompilerGenerated]
	private int <RevealShineIndex>k__BackingField; //Field offset: 0x4C
	[CompilerGenerated]
	private float <RevealShineProgress>k__BackingField; //Field offset: 0x50

	public bool CanSwitchSex
	{
		 get { } //Length: 302
	}

	public bool CanSwitchWeapon
	{
		 get { } //Length: 262
	}

	public override bool HasChanges
	{
		 get { } //Length: 3
	}

	public override string Id
	{
		 get { } //Length: 5
		 set { } //Length: 364
	}

	public bool IsPackOwned
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsRevealShineRequested
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsTimerOver
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public override string LastCanApplyId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public override string OriginalId
	{
		 get { } //Length: 3
	}

	public string RequestedId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public int RevealShineIndex
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public float RevealShineProgress
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public SkinCenterTab SelectedItemTab
	{
		 get { } //Length: 110
	}

	public CharacterSexDescription Sex
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public SkinCenterShopPackPreviewModel() { }

	public void Add(SkinCenterTab itemTab, string id, ITemporaryIdentified ownershipModel) { }

	public void AddCryptoCoins(string id, int cryptoCoins) { }

	public void AddInventoryItem(string id) { }

	public void AddOppositeSexWornItem(CharacterTabDescription characterTab, string id) { }

	public void Clear() { }

	public override void ClearNewlyUnlockedFor(string id) { }

	public void ClearWornItems() { }

	public bool Contains(string id) { }

	public bool get_CanSwitchSex() { }

	public bool get_CanSwitchWeapon() { }

	public override bool get_HasChanges() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public bool get_IsPackOwned() { }

	[CompilerGenerated]
	public bool get_IsRevealShineRequested() { }

	[CompilerGenerated]
	public bool get_IsTimerOver() { }

	[CompilerGenerated]
	public override string get_LastCanApplyId() { }

	public override string get_OriginalId() { }

	[CompilerGenerated]
	public string get_RequestedId() { }

	[CompilerGenerated]
	public int get_RevealShineIndex() { }

	[CompilerGenerated]
	public float get_RevealShineProgress() { }

	public SkinCenterTab get_SelectedItemTab() { }

	[CompilerGenerated]
	public CharacterSexDescription get_Sex() { }

	public override int GetCryptoPriceToBuy() { }

	public override int GetImprisonmentYearsRequired(string id) { }

	public override int GetNewlyUnlockedCount() { }

	public override int GetNewlyUnlockedCountFor(string id) { }

	public override ValueTuple<Int32, Int32> GetParts(string id) { }

	public override bool IsOwned(string id) { }

	public void ResetRevealShine() { }

	public override void set_Id(string value) { }

	[CompilerGenerated]
	public void set_IsPackOwned(bool value) { }

	[CompilerGenerated]
	public void set_IsRevealShineRequested(bool value) { }

	[CompilerGenerated]
	public void set_IsTimerOver(bool value) { }

	[CompilerGenerated]
	public override void set_LastCanApplyId(string value) { }

	[CompilerGenerated]
	public void set_RequestedId(string value) { }

	[CompilerGenerated]
	public void set_RevealShineIndex(int value) { }

	[CompilerGenerated]
	public void set_RevealShineProgress(float value) { }

	[CompilerGenerated]
	public void set_Sex(CharacterSexDescription value) { }

	public void SwitchSex() { }

	public void SwitchWeapon(int offset) { }

	public override bool TryGetAchievementRequired(string id, out AchievementDescription achievementDescription) { }

	public override bool TryGetItem(string id, out IEnumItem item) { }

	public bool TryGetWornItemId(CharacterTabDescription characterTab, out string id) { }

}

