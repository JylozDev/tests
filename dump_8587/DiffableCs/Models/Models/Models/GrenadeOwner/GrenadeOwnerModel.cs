namespace Models.Models.GrenadeOwner;

public class GrenadeOwnerModel
{
	private readonly PublicIdData _ownerPublicId; //Field offset: 0x10
	[CompilerGenerated]
	private string <OwnerName>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <OwnerClanTag>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private PlayerRoleDescription <OwnerRole>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private bool <IsHaveOwner>k__BackingField; //Field offset: 0x30

	public private bool IsHaveOwner
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private string OwnerClanTag
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private string OwnerName
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public long OwnerPublicId
	{
		 get { } //Length: 61
	}

	public private PlayerRoleDescription OwnerRole
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public GrenadeOwnerModel(PublicIdData ownerPublicId) { }

	public void Clear() { }

	[CompilerGenerated]
	public bool get_IsHaveOwner() { }

	[CompilerGenerated]
	public string get_OwnerClanTag() { }

	[CompilerGenerated]
	public string get_OwnerName() { }

	public long get_OwnerPublicId() { }

	[CompilerGenerated]
	public PlayerRoleDescription get_OwnerRole() { }

	public void Set(long ownerPublicId, string ownerName, string ownerClanTag, PlayerRoleDescription ownerRole) { }

	[CompilerGenerated]
	private void set_IsHaveOwner(bool value) { }

	[CompilerGenerated]
	private void set_OwnerClanTag(string value) { }

	[CompilerGenerated]
	private void set_OwnerName(string value) { }

	[CompilerGenerated]
	private void set_OwnerRole(PlayerRoleDescription value) { }

}

