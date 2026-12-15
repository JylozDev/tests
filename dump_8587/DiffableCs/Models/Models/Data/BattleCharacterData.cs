namespace Models.Data;

public class BattleCharacterData : CompositeData
{
	[CompilerGenerated]
	private readonly BattleCharacterCommonData <CommonData>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly BattleCharacterPrivateData <PrivateData>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly BattleCharacterPublicData <PublicData>k__BackingField; //Field offset: 0x30

	public BattleCharacterCommonData CommonData
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BattleCharacterPrivateData PrivateData
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BattleCharacterPublicData PublicData
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	private BattleCharacterData(BattleCharacterCommonData commonData, BattleCharacterPrivateData privateData, BattleCharacterPublicData publicData) { }

	public static BattleCharacterData CreateBattleCharacter() { }

	public static BattleCharacterData CreatePrivateBattleCharacter(BattleCharacterCommonData commonData, BattleCharacterPrivateData privateData) { }

	public static BattleCharacterData CreatePublicBattleCharacter(BattleCharacterCommonData commonData, BattleCharacterPublicData publicData) { }

	[CompilerGenerated]
	public BattleCharacterCommonData get_CommonData() { }

	[CompilerGenerated]
	public BattleCharacterPrivateData get_PrivateData() { }

	[CompilerGenerated]
	public BattleCharacterPublicData get_PublicData() { }

}

