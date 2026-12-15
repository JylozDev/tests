namespace Utils.WwiseTPSO.Runtime.AudioInput;

internal static class AkAudioInputSlots
{
	private struct SlotsTable
	{
		[CompilerGenerated]
		[UnsafeValueType]
		internal struct <DataPointers>e__FixedBuffer
		{
			public long FixedElementField; //Field offset: 0x0

		}

		[CompilerGenerated]
		[UnsafeValueType]
		internal struct <PlayingIds>e__FixedBuffer
		{
			public uint FixedElementField; //Field offset: 0x0

		}

		public int CurrentCount; //Field offset: 0x0
		[FixedBuffer(typeof(uint), 64)]
		public <PlayingIds>e__FixedBuffer PlayingIds; //Field offset: 0x4
		[FixedBuffer(typeof(long), 64)]
		public <DataPointers>e__FixedBuffer DataPointers; //Field offset: 0x108

	}

	private const int _count = 64; //Field offset: 0x0
	private static readonly SharedStatic<SlotsTable> _table; //Field offset: 0x0

	private static SlotsTable* Table
	{
		private get { } //Length: 90
	}

	private static AkAudioInputSlots() { }

	public static bool Add(uint playingId, AudioInputBufferData* audioBufferDataPointer) { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	private static void Clear() { }

	public static AudioInputBufferData* Get(uint playingId) { }

	private static SlotsTable* get_Table() { }

	public static AudioInputBufferData* Remove(uint playingId) { }

}

