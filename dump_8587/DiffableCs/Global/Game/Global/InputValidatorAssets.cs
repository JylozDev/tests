namespace Game.Global;

public class InputValidatorAssets : ScriptableObject, ISerializationCallbackReceiver
{
	[SerializeField]
	private AssetReference _whitespacesTrimName; //Field offset: 0x18
	[SerializeField]
	private AssetReference _whitespacesTrimTag; //Field offset: 0x20
	[SerializeField]
	private AssetReference _whitespacesTrimEmail; //Field offset: 0x28
	[SerializeField]
	private AssetReference _realmId; //Field offset: 0x30
	[SerializeField]
	private AssetReference _onlyDigit; //Field offset: 0x38
	[CompilerGenerated]
	private InstantiateLoadedContent<WhitespacesTrimInputValidator> <WhitespacesTrimName>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private InstantiateLoadedContent<NoWhitespacesTrimInputValidator> <WhitespacesTrimTag>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private InstantiateLoadedContent<NoWhitespacesTrimInputValidator> <WhitespacesTrimEmail>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private InstantiateLoadedContent<RealmIdInputValidator> <RealmId>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private InstantiateLoadedContent<OnlyDigitInputValidator> <OnlyDigit>k__BackingField; //Field offset: 0x60

	public private InstantiateLoadedContent<OnlyDigitInputValidator> OnlyDigit
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private InstantiateLoadedContent<RealmIdInputValidator> RealmId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private InstantiateLoadedContent<NoWhitespacesTrimInputValidator> WhitespacesTrimEmail
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private InstantiateLoadedContent<WhitespacesTrimInputValidator> WhitespacesTrimName
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private InstantiateLoadedContent<NoWhitespacesTrimInputValidator> WhitespacesTrimTag
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public InputValidatorAssets() { }

	[CompilerGenerated]
	public InstantiateLoadedContent<OnlyDigitInputValidator> get_OnlyDigit() { }

	[CompilerGenerated]
	public InstantiateLoadedContent<RealmIdInputValidator> get_RealmId() { }

	[CompilerGenerated]
	public InstantiateLoadedContent<NoWhitespacesTrimInputValidator> get_WhitespacesTrimEmail() { }

	[CompilerGenerated]
	public InstantiateLoadedContent<WhitespacesTrimInputValidator> get_WhitespacesTrimName() { }

	[CompilerGenerated]
	public InstantiateLoadedContent<NoWhitespacesTrimInputValidator> get_WhitespacesTrimTag() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_OnlyDigit(InstantiateLoadedContent<OnlyDigitInputValidator> value) { }

	[CompilerGenerated]
	private void set_RealmId(InstantiateLoadedContent<RealmIdInputValidator> value) { }

	[CompilerGenerated]
	private void set_WhitespacesTrimEmail(InstantiateLoadedContent<NoWhitespacesTrimInputValidator> value) { }

	[CompilerGenerated]
	private void set_WhitespacesTrimName(InstantiateLoadedContent<WhitespacesTrimInputValidator> value) { }

	[CompilerGenerated]
	private void set_WhitespacesTrimTag(InstantiateLoadedContent<NoWhitespacesTrimInputValidator> value) { }

}

