namespace Game.Battle;

public class BattleCharacterViewsBlock : IDisposable
{
	[CompilerGenerated]
	private readonly IDisposableContent<BattleCharacterEntityView> <CharacterView>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IDisposableContent<CharacterWeaponView> <WeaponView>k__BackingField; //Field offset: 0x18

	public IDisposableContent<BattleCharacterEntityView> CharacterView
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IDisposableContent<CharacterWeaponView> WeaponView
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BattleCharacterViewsBlock(IDisposableContent<BattleCharacterEntityView> characterView, IDisposableContent<CharacterWeaponView> weaponView) { }

	public override void Dispose() { }

	[CompilerGenerated]
	public IDisposableContent<BattleCharacterEntityView> get_CharacterView() { }

	[CompilerGenerated]
	public IDisposableContent<CharacterWeaponView> get_WeaponView() { }

}

