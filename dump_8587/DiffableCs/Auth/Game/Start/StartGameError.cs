namespace Game.Start;

[Nullable(0)]
[NullableContext(1)]
public abstract class StartGameError : IEquatable<StartGameError>
{
	[Nullable(0)]
	internal class AddressableDownloadingFailedContentError : Error, IEquatable<AddressableDownloadingFailedContentError>
	{

		public virtual StartGameErrorCode Code
		{
			 get { } //Length: 6
		}

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		[NullableContext(0)]
		public AddressableDownloadingFailedContentError(string Reason) { }

		[CompilerGenerated]
		protected AddressableDownloadingFailedContentError(AddressableDownloadingFailedContentError original) { }

		[CompilerGenerated]
		public virtual StartGameError <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(0)]
		public void Deconstruct(out string Reason) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(Error other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(AddressableDownloadingFailedContentError other) { }

		public virtual StartGameErrorCode get_Code() { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(AddressableDownloadingFailedContentError left, AddressableDownloadingFailedContentError right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(AddressableDownloadingFailedContentError left, AddressableDownloadingFailedContentError right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	internal class AntiCheatGameFileViolationError : StartGameError, IEquatable<AntiCheatGameFileViolationError>
	{
		[CompilerGenerated]
		private readonly string <ViolationMessage>k__BackingField; //Field offset: 0x10

		public virtual StartGameErrorCode Code
		{
			 get { } //Length: 6
		}

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public string ViolationMessage
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public AntiCheatGameFileViolationError(string ViolationMessage) { }

		[CompilerGenerated]
		protected AntiCheatGameFileViolationError(AntiCheatGameFileViolationError original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual StartGameError <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out string ViolationMessage) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(StartGameError other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(AntiCheatGameFileViolationError other) { }

		public virtual StartGameErrorCode get_Code() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public string get_ViolationMessage() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(AntiCheatGameFileViolationError left, AntiCheatGameFileViolationError right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(AntiCheatGameFileViolationError left, AntiCheatGameFileViolationError right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_ViolationMessage(string value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	internal class AntiCheatViolationError : StartGameError, IEquatable<AntiCheatViolationError>
	{
		[CompilerGenerated]
		private readonly string <ViolationMessage>k__BackingField; //Field offset: 0x10

		public virtual StartGameErrorCode Code
		{
			 get { } //Length: 6
		}

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public string ViolationMessage
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public AntiCheatViolationError(string ViolationMessage) { }

		[CompilerGenerated]
		protected AntiCheatViolationError(AntiCheatViolationError original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual StartGameError <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out string ViolationMessage) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(StartGameError other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(AntiCheatViolationError other) { }

		public virtual StartGameErrorCode get_Code() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public string get_ViolationMessage() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(AntiCheatViolationError left, AntiCheatViolationError right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(AntiCheatViolationError left, AntiCheatViolationError right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_ViolationMessage(string value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	internal class BanError : StartGameError, IEquatable<BanError>
	{
		[CompilerGenerated]
		private readonly long <TimeLeft>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly BanReasonDescription <Reason>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private readonly string <GameRulesUrl>k__BackingField; //Field offset: 0x20

		public virtual StartGameErrorCode Code
		{
			 get { } //Length: 3
		}

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public string GameRulesUrl
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public BanReasonDescription Reason
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public long TimeLeft
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 5
		}

		public BanError(long TimeLeft, BanReasonDescription Reason, string GameRulesUrl) { }

		[CompilerGenerated]
		protected BanError(BanError original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual StartGameError <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out long TimeLeft, out BanReasonDescription Reason, out string GameRulesUrl) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(StartGameError other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(BanError other) { }

		public virtual StartGameErrorCode get_Code() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public string get_GameRulesUrl() { }

		[CompilerGenerated]
		public BanReasonDescription get_Reason() { }

		[CompilerGenerated]
		public long get_TimeLeft() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(BanError left, BanError right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(BanError left, BanError right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_GameRulesUrl(string value) { }

		[CompilerGenerated]
		public void set_Reason(BanReasonDescription value) { }

		[CompilerGenerated]
		public void set_TimeLeft(long value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class BuildNumberStartGameError : StartGameError, IEquatable<BuildNumberStartGameError>
	{

		public virtual StartGameErrorCode Code
		{
			 get { } //Length: 6
		}

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		[CompilerGenerated]
		protected BuildNumberStartGameError(BuildNumberStartGameError original) { }

		public BuildNumberStartGameError() { }

		[CompilerGenerated]
		public virtual StartGameError <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(StartGameError other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(BuildNumberStartGameError other) { }

		public virtual StartGameErrorCode get_Code() { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(BuildNumberStartGameError left, BuildNumberStartGameError right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(BuildNumberStartGameError left, BuildNumberStartGameError right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class CheckForCatalogUpdatesFailedError : Error, IEquatable<CheckForCatalogUpdatesFailedError>
	{

		public virtual StartGameErrorCode Code
		{
			 get { } //Length: 6
		}

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		[NullableContext(0)]
		public CheckForCatalogUpdatesFailedError(string Reason) { }

		[CompilerGenerated]
		protected CheckForCatalogUpdatesFailedError(CheckForCatalogUpdatesFailedError original) { }

		[CompilerGenerated]
		public virtual StartGameError <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(0)]
		public void Deconstruct(out string Reason) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(Error other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(CheckForCatalogUpdatesFailedError other) { }

		public virtual StartGameErrorCode get_Code() { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(CheckForCatalogUpdatesFailedError left, CheckForCatalogUpdatesFailedError right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(CheckForCatalogUpdatesFailedError left, CheckForCatalogUpdatesFailedError right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	internal class CompositeStartGameError : StartGameError, IEquatable<CompositeStartGameError>
	{
		[CompilerGenerated]
		private readonly IEnumerable<StartGameError> <StartGameErrors>k__BackingField; //Field offset: 0x10

		public virtual StartGameErrorCode Code
		{
			 get { } //Length: 182
		}

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public IEnumerable<StartGameError> StartGameErrors
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public CompositeStartGameError(IEnumerable<StartGameError> StartGameErrors) { }

		[CompilerGenerated]
		protected CompositeStartGameError(CompositeStartGameError original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual StartGameError <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out IEnumerable<StartGameError>& StartGameErrors) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(StartGameError other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(CompositeStartGameError other) { }

		public virtual StartGameErrorCode get_Code() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public IEnumerable<StartGameError> get_StartGameErrors() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(CompositeStartGameError left, CompositeStartGameError right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(CompositeStartGameError left, CompositeStartGameError right) { }

		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_StartGameErrors(IEnumerable<StartGameError> value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class ConnectionLostError : StartGameError, IEquatable<ConnectionLostError>
	{

		public virtual StartGameErrorCode Code
		{
			 get { } //Length: 6
		}

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		[CompilerGenerated]
		protected ConnectionLostError(ConnectionLostError original) { }

		public ConnectionLostError() { }

		[CompilerGenerated]
		public virtual StartGameError <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(StartGameError other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(ConnectionLostError other) { }

		public virtual StartGameErrorCode get_Code() { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(ConnectionLostError left, ConnectionLostError right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(ConnectionLostError left, ConnectionLostError right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	internal class DecodeFailedConfigError : StartGameError, IEquatable<DecodeFailedConfigError>
	{
		[CompilerGenerated]
		private readonly string <Url>k__BackingField; //Field offset: 0x10

		public virtual StartGameErrorCode Code
		{
			 get { } //Length: 6
		}

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public string Url
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public DecodeFailedConfigError(string Url) { }

		[CompilerGenerated]
		protected DecodeFailedConfigError(DecodeFailedConfigError original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual StartGameError <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out string Url) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(StartGameError other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(DecodeFailedConfigError other) { }

		public virtual StartGameErrorCode get_Code() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public string get_Url() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(DecodeFailedConfigError left, DecodeFailedConfigError right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(DecodeFailedConfigError left, DecodeFailedConfigError right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Url(string value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	internal class DecodeFailedReferencesError : StartGameError, IEquatable<DecodeFailedReferencesError>
	{
		[CompilerGenerated]
		private readonly string <Url>k__BackingField; //Field offset: 0x10

		public virtual StartGameErrorCode Code
		{
			 get { } //Length: 6
		}

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public string Url
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public DecodeFailedReferencesError(string Url) { }

		[CompilerGenerated]
		protected DecodeFailedReferencesError(DecodeFailedReferencesError original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual StartGameError <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out string Url) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(StartGameError other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(DecodeFailedReferencesError other) { }

		public virtual StartGameErrorCode get_Code() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public string get_Url() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(DecodeFailedReferencesError left, DecodeFailedReferencesError right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(DecodeFailedReferencesError left, DecodeFailedReferencesError right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Url(string value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class EosAntiCheatInitializationError : StartGameError, IEquatable<EosAntiCheatInitializationError>
	{

		public virtual StartGameErrorCode Code
		{
			 get { } //Length: 6
		}

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		[CompilerGenerated]
		protected EosAntiCheatInitializationError(EosAntiCheatInitializationError original) { }

		public EosAntiCheatInitializationError() { }

		[CompilerGenerated]
		public virtual StartGameError <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(StartGameError other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(EosAntiCheatInitializationError other) { }

		public virtual StartGameErrorCode get_Code() { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(EosAntiCheatInitializationError left, EosAntiCheatInitializationError right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(EosAntiCheatInitializationError left, EosAntiCheatInitializationError right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class EosAntiCheatModuleNotLoadedError : StartGameError, IEquatable<EosAntiCheatModuleNotLoadedError>
	{
		[CompilerGenerated]
		private readonly int <ErrorCode>k__BackingField; //Field offset: 0x10

		public virtual StartGameErrorCode Code
		{
			 get { } //Length: 6
		}

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public int ErrorCode
		{
			[CompilerGenerated]
			 get { } //Length: 95
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public EosAntiCheatModuleNotLoadedError(int ErrorCode) { }

		[CompilerGenerated]
		protected EosAntiCheatModuleNotLoadedError(EosAntiCheatModuleNotLoadedError original) { }

		[CompilerGenerated]
		public virtual StartGameError <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out int ErrorCode) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(StartGameError other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(EosAntiCheatModuleNotLoadedError other) { }

		public virtual StartGameErrorCode get_Code() { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public int get_ErrorCode() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(EosAntiCheatModuleNotLoadedError left, EosAntiCheatModuleNotLoadedError right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(EosAntiCheatModuleNotLoadedError left, EosAntiCheatModuleNotLoadedError right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_ErrorCode(int value) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	internal class EosAuthorizationError : StartGameError, IEquatable<EosAuthorizationError>
	{
		[CompilerGenerated]
		private readonly string <Reason>k__BackingField; //Field offset: 0x10

		public virtual StartGameErrorCode Code
		{
			 get { } //Length: 6
		}

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public string Reason
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public EosAuthorizationError(string Reason) { }

		[CompilerGenerated]
		protected EosAuthorizationError(EosAuthorizationError original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual StartGameError <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out string Reason) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(StartGameError other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(EosAuthorizationError other) { }

		public virtual StartGameErrorCode get_Code() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public string get_Reason() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(EosAuthorizationError left, EosAuthorizationError right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(EosAuthorizationError left, EosAuthorizationError right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Reason(string value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class EosPlatformInitializationError : StartGameError, IEquatable<EosPlatformInitializationError>
	{

		public virtual StartGameErrorCode Code
		{
			 get { } //Length: 6
		}

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		[CompilerGenerated]
		protected EosPlatformInitializationError(EosPlatformInitializationError original) { }

		public EosPlatformInitializationError() { }

		[CompilerGenerated]
		public virtual StartGameError <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(StartGameError other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(EosPlatformInitializationError other) { }

		public virtual StartGameErrorCode get_Code() { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(EosPlatformInitializationError left, EosPlatformInitializationError right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(EosPlatformInitializationError left, EosPlatformInitializationError right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	internal class Error : StartGameError, IEquatable<Error>
	{
		[CompilerGenerated]
		private readonly string <Reason>k__BackingField; //Field offset: 0x10

		public virtual StartGameErrorCode Code
		{
			 get { } //Length: 6
		}

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public string Reason
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public Error(string Reason) { }

		[CompilerGenerated]
		protected Error(Error original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual StartGameError <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out string Reason) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(StartGameError other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Error other) { }

		public virtual StartGameErrorCode get_Code() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public string get_Reason() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Error left, Error right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Error left, Error right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Reason(string value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	internal class Errors : StartGameError, IEquatable<Errors>
	{
		[CompilerGenerated]
		private readonly IEnumerable<String> <Reasons>k__BackingField; //Field offset: 0x10

		public virtual StartGameErrorCode Code
		{
			 get { } //Length: 6
		}

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public IEnumerable<String> Reasons
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public Errors(IEnumerable<String> Reasons) { }

		[CompilerGenerated]
		protected Errors(Errors original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual StartGameError <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out IEnumerable<String>& Reasons) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(StartGameError other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Errors other) { }

		public virtual StartGameErrorCode get_Code() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public IEnumerable<String> get_Reasons() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Errors left, Errors right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Errors left, Errors right) { }

		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Reasons(IEnumerable<String> value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class GameTokenError : Error, IEquatable<GameTokenError>
	{

		public virtual StartGameErrorCode Code
		{
			 get { } //Length: 6
		}

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		[NullableContext(0)]
		public GameTokenError(string Reason) { }

		[CompilerGenerated]
		protected GameTokenError(GameTokenError original) { }

		[CompilerGenerated]
		public virtual StartGameError <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(0)]
		public void Deconstruct(out string Reason) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(Error other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(GameTokenError other) { }

		public virtual StartGameErrorCode get_Code() { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(GameTokenError left, GameTokenError right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(GameTokenError left, GameTokenError right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class HardwareWarningQuitError : StartGameError, IEquatable<HardwareWarningQuitError>
	{

		public virtual StartGameErrorCode Code
		{
			 get { } //Length: 3
		}

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		[CompilerGenerated]
		protected HardwareWarningQuitError(HardwareWarningQuitError original) { }

		public HardwareWarningQuitError() { }

		[CompilerGenerated]
		public virtual StartGameError <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(StartGameError other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(HardwareWarningQuitError other) { }

		public virtual StartGameErrorCode get_Code() { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(HardwareWarningQuitError left, HardwareWarningQuitError right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(HardwareWarningQuitError left, HardwareWarningQuitError right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	internal class HashFailedReferencesError : StartGameError, IEquatable<HashFailedReferencesError>
	{
		[CompilerGenerated]
		private readonly string <Url>k__BackingField; //Field offset: 0x10

		public virtual StartGameErrorCode Code
		{
			 get { } //Length: 6
		}

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public string Url
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public HashFailedReferencesError(string Url) { }

		[CompilerGenerated]
		protected HashFailedReferencesError(HashFailedReferencesError original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual StartGameError <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out string Url) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(StartGameError other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(HashFailedReferencesError other) { }

		public virtual StartGameErrorCode get_Code() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public string get_Url() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(HashFailedReferencesError left, HashFailedReferencesError right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(HashFailedReferencesError left, HashFailedReferencesError right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Url(string value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	internal class HttpErrors : StartGameError, IEquatable<HttpErrors>
	{
		[CompilerGenerated]
		private readonly IEnumerable<HttpFail> <Reasons>k__BackingField; //Field offset: 0x10

		public virtual StartGameErrorCode Code
		{
			 get { } //Length: 6
		}

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public IEnumerable<HttpFail> Reasons
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public HttpErrors(IEnumerable<HttpFail> Reasons) { }

		[CompilerGenerated]
		protected HttpErrors(HttpErrors original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual StartGameError <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out IEnumerable<HttpFail>& Reasons) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(StartGameError other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(HttpErrors other) { }

		public virtual StartGameErrorCode get_Code() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public IEnumerable<HttpFail> get_Reasons() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(HttpErrors left, HttpErrors right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(HttpErrors left, HttpErrors right) { }

		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Reasons(IEnumerable<HttpFail> value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class LoadingFailedConfigError : HttpErrors, IEquatable<LoadingFailedConfigError>
	{

		public virtual StartGameErrorCode Code
		{
			 get { } //Length: 6
		}

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		[NullableContext(0)]
		public LoadingFailedConfigError(IEnumerable<HttpFail> Reasons) { }

		[CompilerGenerated]
		protected LoadingFailedConfigError(LoadingFailedConfigError original) { }

		[CompilerGenerated]
		public virtual StartGameError <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(0)]
		public void Deconstruct(out IEnumerable<HttpFail>& Reasons) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(HttpErrors other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(LoadingFailedConfigError other) { }

		public virtual StartGameErrorCode get_Code() { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(LoadingFailedConfigError left, LoadingFailedConfigError right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(LoadingFailedConfigError left, LoadingFailedConfigError right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class LoadingFailedContentError : StartGameError, IEquatable<LoadingFailedContentError>
	{

		public virtual StartGameErrorCode Code
		{
			 get { } //Length: 6
		}

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		[CompilerGenerated]
		protected LoadingFailedContentError(LoadingFailedContentError original) { }

		public LoadingFailedContentError() { }

		[CompilerGenerated]
		public virtual StartGameError <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(StartGameError other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(LoadingFailedContentError other) { }

		public virtual StartGameErrorCode get_Code() { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(LoadingFailedContentError left, LoadingFailedContentError right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(LoadingFailedContentError left, LoadingFailedContentError right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class LoadingFailedReferencesError : HttpErrors, IEquatable<LoadingFailedReferencesError>
	{

		public virtual StartGameErrorCode Code
		{
			 get { } //Length: 6
		}

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		[NullableContext(0)]
		public LoadingFailedReferencesError(IEnumerable<HttpFail> Reasons) { }

		[CompilerGenerated]
		protected LoadingFailedReferencesError(LoadingFailedReferencesError original) { }

		[CompilerGenerated]
		public virtual StartGameError <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(0)]
		public void Deconstruct(out IEnumerable<HttpFail>& Reasons) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(HttpErrors other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(LoadingFailedReferencesError other) { }

		public virtual StartGameErrorCode get_Code() { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(LoadingFailedReferencesError left, LoadingFailedReferencesError right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(LoadingFailedReferencesError left, LoadingFailedReferencesError right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	internal class LoginRequestError : StartGameError, IEquatable<LoginRequestError>
	{
		[CompilerGenerated]
		private readonly HttpFail <Fail>k__BackingField; //Field offset: 0x10

		public virtual StartGameErrorCode Code
		{
			 get { } //Length: 95
		}

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public HttpFail Fail
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public LoginRequestError(HttpFail Fail) { }

		[CompilerGenerated]
		protected LoginRequestError(LoginRequestError original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual StartGameError <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out HttpFail Fail) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(StartGameError other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(LoginRequestError other) { }

		public virtual StartGameErrorCode get_Code() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public HttpFail get_Fail() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(LoginRequestError left, LoginRequestError right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(LoginRequestError left, LoginRequestError right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Fail(HttpFail value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class MaintenanceServerStartGameError : StartGameError, IEquatable<MaintenanceServerStartGameError>
	{

		public virtual StartGameErrorCode Code
		{
			 get { } //Length: 3
		}

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		[CompilerGenerated]
		protected MaintenanceServerStartGameError(MaintenanceServerStartGameError original) { }

		public MaintenanceServerStartGameError() { }

		[CompilerGenerated]
		public virtual StartGameError <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(StartGameError other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(MaintenanceServerStartGameError other) { }

		public virtual StartGameErrorCode get_Code() { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(MaintenanceServerStartGameError left, MaintenanceServerStartGameError right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(MaintenanceServerStartGameError left, MaintenanceServerStartGameError right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class NotResolvedInputDevice : StartGameError, IEquatable<NotResolvedInputDevice>
	{

		public virtual StartGameErrorCode Code
		{
			 get { } //Length: 6
		}

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		[CompilerGenerated]
		protected NotResolvedInputDevice(NotResolvedInputDevice original) { }

		public NotResolvedInputDevice() { }

		[CompilerGenerated]
		public virtual StartGameError <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(StartGameError other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(NotResolvedInputDevice other) { }

		public virtual StartGameErrorCode get_Code() { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(NotResolvedInputDevice left, NotResolvedInputDevice right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(NotResolvedInputDevice left, NotResolvedInputDevice right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class ResourceManagerError : Error, IEquatable<ResourceManagerError>
	{

		public virtual StartGameErrorCode Code
		{
			 get { } //Length: 6
		}

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		[NullableContext(0)]
		public ResourceManagerError(string Reason) { }

		[CompilerGenerated]
		protected ResourceManagerError(ResourceManagerError original) { }

		[CompilerGenerated]
		public virtual StartGameError <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(0)]
		public void Deconstruct(out string Reason) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(Error other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(ResourceManagerError other) { }

		public virtual StartGameErrorCode get_Code() { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(ResourceManagerError left, ResourceManagerError right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(ResourceManagerError left, ResourceManagerError right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	internal class SecurityViolationError : StartGameError, IEquatable<SecurityViolationError>
	{
		[CompilerGenerated]
		private readonly string <Details>k__BackingField; //Field offset: 0x10

		public virtual StartGameErrorCode Code
		{
			 get { } //Length: 421
		}

		public string Details
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public SecurityViolationError(string Details) { }

		[CompilerGenerated]
		protected SecurityViolationError(SecurityViolationError original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual StartGameError <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out string Details) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(StartGameError other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(SecurityViolationError other) { }

		public virtual StartGameErrorCode get_Code() { }

		[CompilerGenerated]
		public string get_Details() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(SecurityViolationError left, SecurityViolationError right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(SecurityViolationError left, SecurityViolationError right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Details(string value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	internal class SteamAuthTicketFailedError : StartGameError, IEquatable<SteamAuthTicketFailedError>
	{
		[CompilerGenerated]
		private readonly string <Result>k__BackingField; //Field offset: 0x10

		public virtual StartGameErrorCode Code
		{
			 get { } //Length: 6
		}

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public string Result
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public SteamAuthTicketFailedError(string Result) { }

		[CompilerGenerated]
		protected SteamAuthTicketFailedError(SteamAuthTicketFailedError original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual StartGameError <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out string Result) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(StartGameError other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(SteamAuthTicketFailedError other) { }

		public virtual StartGameErrorCode get_Code() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public string get_Result() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(SteamAuthTicketFailedError left, SteamAuthTicketFailedError right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(SteamAuthTicketFailedError left, SteamAuthTicketFailedError right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Result(string value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class SteamAuthTicketInvalidError : StartGameError, IEquatable<SteamAuthTicketInvalidError>
	{
		[CompilerGenerated]
		private readonly bool <LoggedOn>k__BackingField; //Field offset: 0x10

		public virtual StartGameErrorCode Code
		{
			 get { } //Length: 6
		}

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		public bool LoggedOn
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public SteamAuthTicketInvalidError(bool LoggedOn) { }

		[CompilerGenerated]
		protected SteamAuthTicketInvalidError(SteamAuthTicketInvalidError original) { }

		[CompilerGenerated]
		public virtual StartGameError <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out bool LoggedOn) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(StartGameError other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(SteamAuthTicketInvalidError other) { }

		public virtual StartGameErrorCode get_Code() { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public bool get_LoggedOn() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(SteamAuthTicketInvalidError left, SteamAuthTicketInvalidError right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(SteamAuthTicketInvalidError left, SteamAuthTicketInvalidError right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_LoggedOn(bool value) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class SteamAuthTicketTimeoutError : StartGameError, IEquatable<SteamAuthTicketTimeoutError>
	{

		public virtual StartGameErrorCode Code
		{
			 get { } //Length: 6
		}

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		[CompilerGenerated]
		protected SteamAuthTicketTimeoutError(SteamAuthTicketTimeoutError original) { }

		public SteamAuthTicketTimeoutError() { }

		[CompilerGenerated]
		public virtual StartGameError <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(StartGameError other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(SteamAuthTicketTimeoutError other) { }

		public virtual StartGameErrorCode get_Code() { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(SteamAuthTicketTimeoutError left, SteamAuthTicketTimeoutError right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(SteamAuthTicketTimeoutError left, SteamAuthTicketTimeoutError right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class SteamInitializationError : Error, IEquatable<SteamInitializationError>
	{

		public virtual StartGameErrorCode Code
		{
			 get { } //Length: 6
		}

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		[NullableContext(0)]
		public SteamInitializationError(string Reason) { }

		[CompilerGenerated]
		protected SteamInitializationError(SteamInitializationError original) { }

		[CompilerGenerated]
		public virtual StartGameError <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(0)]
		public void Deconstruct(out string Reason) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(Error other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(SteamInitializationError other) { }

		public virtual StartGameErrorCode get_Code() { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(SteamInitializationError left, SteamInitializationError right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(SteamInitializationError left, SteamInitializationError right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	internal class UnhandledException : StartGameError, IEquatable<UnhandledException>
	{
		[CompilerGenerated]
		private readonly string <Condition>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly string <StackTrace>k__BackingField; //Field offset: 0x18

		public virtual StartGameErrorCode Code
		{
			 get { } //Length: 6
		}

		public string Condition
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public string StackTrace
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public UnhandledException(string Condition, string StackTrace) { }

		[CompilerGenerated]
		protected UnhandledException(UnhandledException original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual StartGameError <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out string Condition, out string StackTrace) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(StartGameError other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(UnhandledException other) { }

		public virtual StartGameErrorCode get_Code() { }

		[CompilerGenerated]
		public string get_Condition() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public string get_StackTrace() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(UnhandledException left, UnhandledException right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(UnhandledException left, UnhandledException right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Condition(string value) { }

		[CompilerGenerated]
		public void set_StackTrace(string value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class UpdateCatalogsFailedError : Error, IEquatable<UpdateCatalogsFailedError>
	{

		public virtual StartGameErrorCode Code
		{
			 get { } //Length: 6
		}

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		[NullableContext(0)]
		public UpdateCatalogsFailedError(string Reason) { }

		[CompilerGenerated]
		protected UpdateCatalogsFailedError(UpdateCatalogsFailedError original) { }

		[CompilerGenerated]
		public virtual StartGameError <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(0)]
		public void Deconstruct(out string Reason) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(Error other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(UpdateCatalogsFailedError other) { }

		public virtual StartGameErrorCode get_Code() { }

		[CompilerGenerated]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(UpdateCatalogsFailedError left, UpdateCatalogsFailedError right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(UpdateCatalogsFailedError left, UpdateCatalogsFailedError right) { }

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[NullableContext(0)]
	internal class VersionNotFoundConfigError : StartGameError, IEquatable<VersionNotFoundConfigError>
	{
		[CompilerGenerated]
		private readonly string <Version>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly string <Url>k__BackingField; //Field offset: 0x18

		public virtual StartGameErrorCode Code
		{
			 get { } //Length: 6
		}

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public string Url
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public string Version
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public VersionNotFoundConfigError(string Version, string Url) { }

		[CompilerGenerated]
		protected VersionNotFoundConfigError(VersionNotFoundConfigError original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual StartGameError <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out string Version, out string Url) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(StartGameError other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(VersionNotFoundConfigError other) { }

		public virtual StartGameErrorCode get_Code() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public string get_Url() { }

		[CompilerGenerated]
		public string get_Version() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(VersionNotFoundConfigError left, VersionNotFoundConfigError right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(VersionNotFoundConfigError left, VersionNotFoundConfigError right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Url(string value) { }

		[CompilerGenerated]
		public void set_Version(string value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}


	public abstract StartGameErrorCode Code
	{
		 get { } //Length: 0
	}

	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		 get { } //Length: 77
	}

	[CompilerGenerated]
	protected StartGameError(StartGameError original) { }

	protected StartGameError() { }

	[CompilerGenerated]
	public abstract StartGameError <Clone>$() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(StartGameError other) { }

	public abstract StartGameErrorCode get_Code() { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(StartGameError left, StartGameError right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(StartGameError left, StartGameError right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

