namespace Models.References.DirtyingSettings;

[Extension]
public static class DirtyingLevelSettingsBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<Byte> <>9__0_0; //Field offset: 0x8
		public static ItemWriteDelegate<DirtySurfaceModifiers> <>9__0_1; //Field offset: 0x10
		public static ItemWriteDelegate<Byte> <>9__0_2; //Field offset: 0x18
		public static ItemWriteDelegate<DirtySurfaceModifiers> <>9__0_3; //Field offset: 0x20
		public static ItemReadDelegate<Byte> <>9__1_0; //Field offset: 0x28
		public static ItemReadDelegate<DirtySurfaceModifiers> <>9__1_1; //Field offset: 0x30
		public static ItemReadDelegate<Byte> <>9__1_2; //Field offset: 0x38
		public static ItemReadDelegate<DirtySurfaceModifiers> <>9__1_3; //Field offset: 0x40

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadDirtyingLevelSettings>b__1_0(IBinaryReadStream stream1, out byte key1) { }

		internal bool <TryReadDirtyingLevelSettings>b__1_1(IBinaryReadStream stream1, out DirtySurfaceModifiers value1) { }

		internal bool <TryReadDirtyingLevelSettings>b__1_2(IBinaryReadStream stream1, out byte key1) { }

		internal bool <TryReadDirtyingLevelSettings>b__1_3(IBinaryReadStream stream1, out DirtySurfaceModifiers value1) { }

		internal void <WriteDirtyingLevelSettings>b__0_0(IBinaryWriteStream stream1, byte key1) { }

		internal void <WriteDirtyingLevelSettings>b__0_1(IBinaryWriteStream stream1, DirtySurfaceModifiers value1) { }

		internal void <WriteDirtyingLevelSettings>b__0_2(IBinaryWriteStream stream1, byte key1) { }

		internal void <WriteDirtyingLevelSettings>b__0_3(IBinaryWriteStream stream1, DirtySurfaceModifiers value1) { }

	}


	[Extension]
	public static bool TryReadDirtyingLevelSettings(IBinaryReadStream stream0, out DirtyingLevelSettings value0) { }

	[Extension]
	public static void WriteDirtyingLevelSettings(IBinaryWriteStream stream0, DirtyingLevelSettings value) { }

}

