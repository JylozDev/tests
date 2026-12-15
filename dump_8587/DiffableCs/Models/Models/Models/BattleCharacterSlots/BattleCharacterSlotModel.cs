namespace Models.Models.BattleCharacterSlots;

public class BattleCharacterSlotModel
{
	private const int _defaultEntityId = -1; //Field offset: 0x0
	private readonly BattleCharacterSlotData _data; //Field offset: 0x10
	[CompilerGenerated]
	private readonly BattleCharacterSlotDescription <Description>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <Nickname>k__BackingField; //Field offset: 0x20

	public string ClanTag
	{
		 get { } //Length: 79
	}

	public BattleCharacterSlotDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int EntityId
	{
		 get { } //Length: 79
	}

	public string EOSProductUserId
	{
		 get { } //Length: 79
		 set { } //Length: 34
	}

	public bool HasChatAccess
	{
		 get { } //Length: 79
	}

	public bool IsEmpty
	{
		 get { } //Length: 86
	}

	public private string Nickname
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public long PublicId
	{
		 get { } //Length: 79
	}

	public BattleCharacterSlotModel(BattleCharacterSlotData data, BattleCharacterSlotDescription description) { }

	public string get_ClanTag() { }

	[CompilerGenerated]
	public BattleCharacterSlotDescription get_Description() { }

	public int get_EntityId() { }

	public string get_EOSProductUserId() { }

	public bool get_HasChatAccess() { }

	public bool get_IsEmpty() { }

	[CompilerGenerated]
	public string get_Nickname() { }

	public long get_PublicId() { }

	public void Set(int entityId, long publicId) { }

	public void set_EOSProductUserId(string value) { }

	[CompilerGenerated]
	private void set_Nickname(string value) { }

	public void SetClanTag(string tag) { }

	public void SetHasChatAccess(bool hasChatAccess) { }

	public void SetNickname(string nickname) { }

	public void Unset() { }

}

