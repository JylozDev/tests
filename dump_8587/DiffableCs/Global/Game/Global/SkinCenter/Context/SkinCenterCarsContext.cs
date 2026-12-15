namespace Game.Global.SkinCenter.Context;

public class SkinCenterCarsContext : ISkinCenterItemContext, ISkinCenterSelectableContext, ISkinCenterHoverContext
{
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x18
	private readonly CarSlotDescription _slotDescription; //Field offset: 0x20
	private readonly CarSkinViewDescriptions _viewDescriptions; //Field offset: 0x28
	private readonly TemporaryEnumValue<CarDescription> _model; //Field offset: 0x30
	private readonly AchievementsModel _achievementsModel; //Field offset: 0x38
	[CompilerGenerated]
	private readonly CellDescription <CellDescription>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private bool <IsClicked>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private bool <IsBeganHover>k__BackingField; //Field offset: 0x49

	public override ISkinCenterCellViewDescription Cell
	{
		 get { } //Length: 93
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
		 get { } //Length: 3
	}

	public override int MaxParts
	{
		 get { } //Length: 3
	}

	public override LocalizedString Name
	{
		 get { } //Length: 103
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
		 get { } //Length: 42
	}

	public override int OwnedParts
	{
		 get { } //Length: 3
	}

	public override RarityItem Rarity
	{
		 get { } //Length: 102
	}

	public override bool Selected
	{
		 get { } //Length: 3
	}

	public SkinCenterCarsContext(GlobalModel globalModel, SkinCenterDialogModel dialogModel, CarSlotDescription slotDescription, CarSkinViewDescriptions viewDescriptions, TemporaryEnumValue<CarDescription> model, CellDescription cellDescription, AchievementsModel achievementsModel) { }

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

