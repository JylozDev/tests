namespace Game.Global.SkinCenter.Context;

public class SkinCenterCellContext : ISkinCenterItemContext, ISkinCenterSelectableContext, ISkinCenterHoverContext
{
	private readonly ITemporaryIdentified _model; //Field offset: 0x10
	private readonly string _id; //Field offset: 0x18
	private readonly CustomizerViewDescription _customizerViewDescription; //Field offset: 0x20
	[CompilerGenerated]
	private readonly ISkinCenterCellViewDescription <Cell>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly CellDescription <CellDescription>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly bool <NeedImprisonment>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly bool <NeedAchievement>k__BackingField; //Field offset: 0x39
	[CompilerGenerated]
	private readonly bool <NeedPack>k__BackingField; //Field offset: 0x3A
	[CompilerGenerated]
	private readonly bool <NeedBattlePass>k__BackingField; //Field offset: 0x3B
	[CompilerGenerated]
	private readonly bool <NeedDebt>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private bool <IsClicked>k__BackingField; //Field offset: 0x3D
	[CompilerGenerated]
	private bool <IsBeganHover>k__BackingField; //Field offset: 0x3E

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
		 get { } //Length: 14
	}

	public override bool Confirmed
	{
		 get { } //Length: 88
	}

	public override bool HasCoins
	{
		 get { } //Length: 3
	}

	public override bool HasParts
	{
		 get { } //Length: 87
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
		 get { } //Length: 195
	}

	public override int MaxParts
	{
		 get { } //Length: 82
	}

	public override LocalizedString Name
	{
		 get { } //Length: 3
	}

	public override bool NeedAchievement
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override bool NeedBattlePass
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override bool NeedDebt
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override bool NeedImprisonment
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override bool NeedPack
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override int NewlyUnlockedCount
	{
		 get { } //Length: 195
	}

	public override int OwnedParts
	{
		 get { } //Length: 77
	}

	public override RarityItem Rarity
	{
		 get { } //Length: 73
	}

	public override bool Selected
	{
		 get { } //Length: 85
	}

	public SkinCenterCellContext(ITemporaryIdentified model, string id, ISkinCenterCellViewDescription cellViewDescription, CustomizerViewDescription customizerViewDescription, CellDescription cellDescription, bool needImprisonment, bool needAchievement, bool needPack, bool needBattlePass, bool needDebt) { }

	[CompilerGenerated]
	public override ISkinCenterCellViewDescription get_Cell() { }

	[CompilerGenerated]
	public override CellDescription get_CellDescription() { }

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

	[CompilerGenerated]
	public override bool get_NeedAchievement() { }

	[CompilerGenerated]
	public override bool get_NeedBattlePass() { }

	[CompilerGenerated]
	public override bool get_NeedDebt() { }

	[CompilerGenerated]
	public override bool get_NeedImprisonment() { }

	[CompilerGenerated]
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

