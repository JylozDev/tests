namespace Game.Battle;

public class StartGameModel
{
	[CompilerGenerated]
	private readonly SkinCenterModel <UserSkinCenterModel>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private LocationDescription <StartGameLocation>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <IsActive>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private bool <IsBattleLoadingCompleted>k__BackingField; //Field offset: 0x21
	[CompilerGenerated]
	private readonly CharacterCustomizationDialogActivityModel <CustomizationDialogActivityModel>k__BackingField; //Field offset: 0x28

	public CharacterCustomizationDialogActivityModel CustomizationDialogActivityModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsActive
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsBattleLoadingCompleted
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public LocationDescription StartGameLocation
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public SkinCenterModel UserSkinCenterModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public StartGameModel(UserClientData userData) { }

	[CompilerGenerated]
	public CharacterCustomizationDialogActivityModel get_CustomizationDialogActivityModel() { }

	[CompilerGenerated]
	public bool get_IsActive() { }

	[CompilerGenerated]
	public bool get_IsBattleLoadingCompleted() { }

	[CompilerGenerated]
	public LocationDescription get_StartGameLocation() { }

	[CompilerGenerated]
	public SkinCenterModel get_UserSkinCenterModel() { }

	[CompilerGenerated]
	public void set_IsActive(bool value) { }

	[CompilerGenerated]
	public void set_IsBattleLoadingCompleted(bool value) { }

	[CompilerGenerated]
	public void set_StartGameLocation(LocationDescription value) { }

}

