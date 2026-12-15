//Type is in global namespace

public static class AkBankManager
{
	private class AsyncBankHandle : BankHandle
	{
		private readonly BankCallback bankCallback; //Field offset: 0x28

		public AsyncBankHandle(string name, BankCallback callback, AkBankTypeEnum bankType) { }

		public virtual AKRESULT DoLoadBank() { }

		private static void GlobalBankCallback(uint in_bankID, IntPtr in_pInMemoryBankPtr, AKRESULT in_eLoadResult, object in_Cookie) { }

	}

	private class BankHandle
	{
		protected readonly string bankName; //Field offset: 0x10
		protected uint m_BankID; //Field offset: 0x18
		protected AkBankTypeEnum m_BankType; //Field offset: 0x1C
		[CompilerGenerated]
		private int <RefCount>k__BackingField; //Field offset: 0x20

		public private int RefCount
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			private set { } //Length: 4
		}

		public BankHandle(string name, AkBankTypeEnum bankType) { }

		public void DecRef() { }

		public override AKRESULT DoLoadBank() { }

		[CompilerGenerated]
		public int get_RefCount() { }

		public void IncRef() { }

		public uint LoadBank() { }

		protected void LogLoadResult(AKRESULT result) { }

		[CompilerGenerated]
		private void set_RefCount(int value) { }

		public override void UnloadBank(bool remove = true) { }

	}

	private class DecodableBankHandle : BankHandle
	{
		private readonly bool decodeBank; //Field offset: 0x28
		private readonly string decodedBankPath; //Field offset: 0x30
		private readonly bool saveDecodedBank; //Field offset: 0x38

		public DecodableBankHandle(string name, bool save) { }

		public virtual AKRESULT DoLoadBank() { }

		public virtual void UnloadBank(bool remove = true) { }

	}

	private static readonly Dictionary<String, BankHandle> m_BankHandles; //Field offset: 0x0
	private static readonly List<BankHandle> BanksToUnload; //Field offset: 0x8

	private static AkBankManager() { }

	public static void DoUnloadBanks() { }

	private static string GetBankHandleName(string bankName, AkBankTypeEnum bankType) { }

	public static uint LoadBank(string name, bool decodeBank, bool saveDecodedBank, AkBankTypeEnum bankType = 0) { }

	public static uint LoadBankAsync(string name, BankCallback callback = null, AkBankTypeEnum bankType = 0) { }

	public static void LoadInitBank(bool doReset = true) { }

	public static void ReloadAllBanks() { }

	internal static void Reset() { }

	public static void UnloadAllBanks() { }

	public static void UnloadBank(string name, AkBankTypeEnum bankType = 0) { }

	public static void UnloadInitBank() { }

}

