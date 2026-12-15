namespace DevToDev.Migration.Platform;

internal class UserStorageReader : IUserStorageReader
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<JToken, String> <>9__0_2; //Field offset: 0x8
		public static Func<JToken, Int32> <>9__0_0; //Field offset: 0x10
		public static Func<JToken, String> <>9__0_1; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal int <Read>b__0_0(JToken tutorialStepsValue) { }

		internal string <Read>b__0_1(JToken item) { }

		internal string <Read>b__0_2(JToken item) { }

	}


	public UserStorageReader() { }

	public override UserStorageMigrationData Read(string json) { }

}

