namespace Game.Battle;

public class OverlayModel
{
	private readonly Dictionary<BattleCharacterSlotModel, CharacterOverlayModel> _overlayDict; //Field offset: 0x10
	public readonly ReadOnlyDictionaryNonAlloc<BattleCharacterSlotModel, CharacterOverlayModel> OverlayDict; //Field offset: 0x18
	[CompilerGenerated]
	private string <LocalizedUnknownNickname>k__BackingField; //Field offset: 0x20

	public string LocalizedUnknownNickname
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public OverlayModel() { }

	public void Add(BattleCharacterSlotModel slot, CharacterOverlayModel model) { }

	public void Clear() { }

	[CompilerGenerated]
	public string get_LocalizedUnknownNickname() { }

	public void Remove(BattleCharacterSlotModel slot) { }

	[CompilerGenerated]
	public void set_LocalizedUnknownNickname(string value) { }

	public bool TryGetValue(BattleCharacterSlotModel slot, out CharacterOverlayModel model) { }

}

