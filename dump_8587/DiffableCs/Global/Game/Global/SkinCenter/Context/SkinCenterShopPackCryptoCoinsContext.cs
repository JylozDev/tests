namespace Game.Global.SkinCenter.Context;

public class SkinCenterShopPackCryptoCoinsContext : ISkinCenterItemContext, ISkinCenterSelectableContext, ISkinCenterHoverContext
{
	private readonly SkinCenterShopPackPreviewModel _previewModel; //Field offset: 0x10
	private readonly string _id; //Field offset: 0x18
	[CompilerGenerated]
	private readonly ISkinCenterCellViewDescription <Cell>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly CellDescription <CellDescription>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private bool <IsClicked>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private bool <IsBeganHover>k__BackingField; //Field offset: 0x31
	[CompilerGenerated]
	private readonly Money <Coins>k__BackingField; //Field offset: 0x38

	public override ISkinCenterCellViewDescription Cell
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override CellDescription CellDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override Money Coins
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public override bool Confirmed
	{
		 get { } //Length: 3
	}

	public override bool HasCoins
	{
		 get { } //Length: 3
	}

	public override bool HasParts
	{
		 get { } //Length: 3
	}

	public override int Index
	{
		 get { } //Length: 3
	}

	public override bool IsBeganHover
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public override bool IsClicked
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public override bool IsOwned
	{
		 get { } //Length: 27
	}

	public override int MaxParts
	{
		 get { } //Length: 3
	}

	public override LocalizedString Name
	{
		 get { } //Length: 189
	}

	public override bool NeedAchievement
	{
		 get { } //Length: 3
	}

	public override bool NeedBattlePass
	{
		 get { } //Length: 3
	}

	public override bool NeedDebt
	{
		 get { } //Length: 3
	}

	public override bool NeedImprisonment
	{
		 get { } //Length: 3
	}

	public override bool NeedPack
	{
		 get { } //Length: 3
	}

	public override int NewlyUnlockedCount
	{
		 get { } //Length: 29
	}

	public override int OwnedParts
	{
		 get { } //Length: 3
	}

	public override RarityItem Rarity
	{
		 get { } //Length: 73
	}

	public override bool Selected
	{
		 get { } //Length: 38
	}

	public SkinCenterShopPackCryptoCoinsContext(SkinCenterShopPackPreviewModel previewModel, string id, int cryptoCoins, ISkinCenterCellViewDescription cellViewDescription, CellDescription cellDescription) { }

	[CompilerGenerated]
	public override ISkinCenterCellViewDescription get_Cell() { }

	[CompilerGenerated]
	public override CellDescription get_CellDescription() { }

	[CompilerGenerated]
	public override Money get_Coins() { }

	public override bool get_Confirmed() { }

	public override bool get_HasCoins() { }

	public override bool get_HasParts() { }

	public override int get_Index() { }

	[CompilerGenerated]
	public override bool get_IsBeganHover() { }

	[CompilerGenerated]
	public override bool get_IsClicked() { }

	public override bool get_IsOwned() { }

	public override int get_MaxParts() { }

	public override LocalizedString get_Name() { }

	public override bool get_NeedAchievement() { }

	public override bool get_NeedBattlePass() { }

	public override bool get_NeedDebt() { }

	public override bool get_NeedImprisonment() { }

	public override bool get_NeedPack() { }

	public override int get_NewlyUnlockedCount() { }

	public override int get_OwnedParts() { }

	public override RarityItem get_Rarity() { }

	public override bool get_Selected() { }

	public override Sprite GetEmptyIconBySexData(CharacterSexDescription sexData) { }

	public override Sprite GetIconBySexData(CharacterSexDescription sexData) { }

	public override void OnBeginHover() { }

	public override void OnSelect() { }

	[CompilerGenerated]
	public override void set_IsBeganHover(bool value) { }

	[CompilerGenerated]
	public override void set_IsClicked(bool value) { }

}

