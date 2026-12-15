namespace UI;

public class UiGraphGridView : MonoBehaviour
{
	internal class AxisLabel : IEquatable<AxisLabel>
	{
		[CompilerGenerated]
		private readonly long <Position>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly string <Text>k__BackingField; //Field offset: 0x18

		[CompilerGenerated]
		[Nullable(1)]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public long Position
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public string Text
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public AxisLabel(long Position, string Text) { }

		[CompilerGenerated]
		protected AxisLabel(AxisLabel original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public override AxisLabel <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out long Position, out string Text) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(AxisLabel other) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected override Type get_EqualityContract() { }

		[CompilerGenerated]
		public long get_Position() { }

		[CompilerGenerated]
		public string get_Text() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(AxisLabel left, AxisLabel right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(AxisLabel left, AxisLabel right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected override bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[SerializeField]
	private RectTransform _viewport; //Field offset: 0x20
	[SerializeField]
	[Space]
	private RectTransform _horizontalSeparatorsRoot; //Field offset: 0x28
	[SerializeField]
	private List<UiGraphSeparatorView> _horizontalSeparators; //Field offset: 0x30
	[SerializeField]
	[Space]
	private RectTransform _verticalSeparatorsRoot; //Field offset: 0x38
	[SerializeField]
	private List<UiGraphSeparatorView> _verticalSeparators; //Field offset: 0x40
	private readonly List<UiGraphSeparatorView> _horizontalLabels; //Field offset: 0x48
	private readonly List<UiGraphSeparatorView> _verticalLabels; //Field offset: 0x50
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Min", "Interval"})]
	private ValueTuple<Int64, Int64> _horizontalAxis; //Field offset: 0x58
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Min", "Interval"})]
	private ValueTuple<Int64, Int64> _verticalAxis; //Field offset: 0x68

	public UiGraphGridView() { }

	private static UiGraphSeparatorView GetSeparator(List<UiGraphSeparatorView> separators, UiGraphSeparatorView template, RectTransform root, int index) { }

	public void SetHorizontalAxis(long min, long max, long interval, long highlightedInterval = 0) { }

	public void SetHorizontalLabels(List<AxisLabel> labels) { }

	public void SetVerticalAxis(long min, long max, long interval, long highlightedInterval = 0) { }

	public void SetVerticalLabels(List<AxisLabel> labels) { }

	private static void UpdateLabels(List<UiGraphSeparatorView> separators, List<UiGraphSeparatorView> labeledSeparators, ValueTuple<Int64, Int64> axis, List<AxisLabel> labels) { }

	public void UpdateLabelsVisibility() { }

	private static void UpdateLabelsVisibility(List<UiGraphSeparatorView> labeledSeparators, RectTransform viewport, bool isHorizontal) { }

	private static void UpdateSeparators(List<UiGraphSeparatorView> separators, RectTransform root, long range, long interval, long highlightedInterval) { }

}

