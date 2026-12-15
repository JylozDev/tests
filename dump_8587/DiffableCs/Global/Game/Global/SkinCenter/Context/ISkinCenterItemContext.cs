namespace Game.Global.SkinCenter.Context;

public interface ISkinCenterItemContext : ISkinCenterSelectableContext, ISkinCenterHoverContext
{

	public ISkinCenterCellViewDescription Cell
	{
		 get { } //Length: 0
	}

	public CellDescription CellDescription
	{
		 get { } //Length: 0
	}

	public Money Coins
	{
		 get { } //Length: 0
	}

	public bool Confirmed
	{
		 get { } //Length: 0
	}

	public bool HasCoins
	{
		 get { } //Length: 0
	}

	public bool HasParts
	{
		 get { } //Length: 0
	}

	public int Index
	{
		 get { } //Length: 0
	}

	public bool IsOwned
	{
		 get { } //Length: 0
	}

	public int MaxParts
	{
		 get { } //Length: 0
	}

	public LocalizedString Name
	{
		 get { } //Length: 0
	}

	public bool NeedAchievement
	{
		 get { } //Length: 0
	}

	public bool NeedBattlePass
	{
		 get { } //Length: 0
	}

	public bool NeedDebt
	{
		 get { } //Length: 0
	}

	public bool NeedImprisonment
	{
		 get { } //Length: 0
	}

	public bool NeedPack
	{
		 get { } //Length: 0
	}

	public int NewlyUnlockedCount
	{
		 get { } //Length: 0
	}

	public int OwnedParts
	{
		 get { } //Length: 0
	}

	public RarityItem Rarity
	{
		 get { } //Length: 0
	}

	public bool Selected
	{
		 get { } //Length: 0
	}

	public ISkinCenterCellViewDescription get_Cell() { }

	public CellDescription get_CellDescription() { }

	public Money get_Coins() { }

	public bool get_Confirmed() { }

	public bool get_HasCoins() { }

	public bool get_HasParts() { }

	public int get_Index() { }

	public bool get_IsOwned() { }

	public int get_MaxParts() { }

	public LocalizedString get_Name() { }

	public bool get_NeedAchievement() { }

	public bool get_NeedBattlePass() { }

	public bool get_NeedDebt() { }

	public bool get_NeedImprisonment() { }

	public bool get_NeedPack() { }

	public int get_NewlyUnlockedCount() { }

	public int get_OwnedParts() { }

	public RarityItem get_Rarity() { }

	public bool get_Selected() { }

	public Sprite GetEmptyIconBySexData(CharacterSexDescription sexData) { }

	public Sprite GetIconBySexData(CharacterSexDescription sexData) { }

}

