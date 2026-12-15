namespace DevToDev.Analytics;

internal class UserCardProxy : IPlatformUserCard
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		public UserCardProxy <>4__this; //Field offset: 0x10
		public String[] keys; //Field offset: 0x18

		public <>c__DisplayClass10_0() { }

		internal void <Unset>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_0
	{
		public UserCardProxy <>4__this; //Field offset: 0x10
		public string key; //Field offset: 0x18
		public long value; //Field offset: 0x20

		public <>c__DisplayClass11_0() { }

		internal void <Increment>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		public UserCardProxy <>4__this; //Field offset: 0x10
		public string key; //Field offset: 0x18
		public double value; //Field offset: 0x20

		public <>c__DisplayClass12_0() { }

		internal void <Increment>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public UserCardProxy <>4__this; //Field offset: 0x10
		public bool value; //Field offset: 0x18

		public <>c__DisplayClass3_0() { }

		internal void <SetTester>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public UserCardProxy <>4__this; //Field offset: 0x10
		public bool value; //Field offset: 0x18

		public <>c__DisplayClass4_0() { }

		internal void <SetCheater>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public UserCardProxy <>4__this; //Field offset: 0x10
		public string key; //Field offset: 0x18
		public Action<Object> onGet; //Field offset: 0x20

		public <>c__DisplayClass5_0() { }

		internal void <Get>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		public UserCardProxy <>4__this; //Field offset: 0x10
		public string key; //Field offset: 0x18
		public bool value; //Field offset: 0x20

		public <>c__DisplayClass6_0() { }

		internal void <Set>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		public UserCardProxy <>4__this; //Field offset: 0x10
		public string key; //Field offset: 0x18
		public long value; //Field offset: 0x20

		public <>c__DisplayClass7_0() { }

		internal void <Set>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		public UserCardProxy <>4__this; //Field offset: 0x10
		public string key; //Field offset: 0x18
		public double value; //Field offset: 0x20

		public <>c__DisplayClass8_0() { }

		internal void <Set>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		public UserCardProxy <>4__this; //Field offset: 0x10
		public string key; //Field offset: 0x18
		public string value; //Field offset: 0x20

		public <>c__DisplayClass9_0() { }

		internal void <Set>b__0() { }

	}

	private IPlatformUserCard platformUserCard; //Field offset: 0x10

	private IPlatformUserCard PlatformUserCard
	{
		private get { } //Length: 63
	}

	public UserCardProxy() { }

	[CompilerGenerated]
	private void <ClearUser>b__13_0() { }

	public override void ClearUser() { }

	public override void Get(string key, Action<Object> onGet) { }

	private IPlatformUserCard get_PlatformUserCard() { }

	public override void Increment(string key, long value) { }

	public override void Increment(string key, double value) { }

	public override void Set(string key, bool value) { }

	public override void Set(string key, long value) { }

	public override void Set(string key, double value) { }

	public override void Set(string key, string value) { }

	public override void SetCheater(bool value) { }

	public override void SetTester(bool value) { }

	public override void Unset(String[] keys) { }

}

