namespace UnityEngine.UIElements;

public struct TextAutoSize : IEquatable<TextAutoSize>
{
	public class PropertyBag : ContainerPropertyBag<TextAutoSize>
	{
		private class MaxSizeProperty : Property<TextAutoSize, Length>
		{
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			private readonly string <Name>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

			public virtual bool IsReadOnly
			{
				[CompilerGenerated]
				 get { } //Length: 5
			}

			public virtual string Name
			{
				[CompilerGenerated]
				 get { } //Length: 5
			}

			public MaxSizeProperty() { }

			[CompilerGenerated]
			public virtual bool get_IsReadOnly() { }

			[CompilerGenerated]
			public virtual string get_Name() { }

			public virtual Length GetValue(ref TextAutoSize container) { }

			public virtual void SetValue(ref TextAutoSize container, Length value) { }

		}

		private class MinSizeProperty : Property<TextAutoSize, Length>
		{
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			private readonly string <Name>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

			public virtual bool IsReadOnly
			{
				[CompilerGenerated]
				 get { } //Length: 5
			}

			public virtual string Name
			{
				[CompilerGenerated]
				 get { } //Length: 5
			}

			public MinSizeProperty() { }

			[CompilerGenerated]
			public virtual bool get_IsReadOnly() { }

			[CompilerGenerated]
			public virtual string get_Name() { }

			public virtual Length GetValue(ref TextAutoSize container) { }

			public virtual void SetValue(ref TextAutoSize container, Length value) { }

		}

		private class ModeProperty : Property<TextAutoSize, TextAutoSizeMode>
		{
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			private readonly string <Name>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

			public virtual bool IsReadOnly
			{
				[CompilerGenerated]
				 get { } //Length: 5
			}

			public virtual string Name
			{
				[CompilerGenerated]
				 get { } //Length: 5
			}

			public ModeProperty() { }

			[CompilerGenerated]
			public virtual bool get_IsReadOnly() { }

			[CompilerGenerated]
			public virtual string get_Name() { }

			public virtual TextAutoSizeMode GetValue(ref TextAutoSize container) { }

			public virtual void SetValue(ref TextAutoSize container, TextAutoSizeMode value) { }

		}


		public PropertyBag() { }

	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private TextAutoSizeMode <mode>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Length <minSize>k__BackingField; //Field offset: 0x4
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Length <maxSize>k__BackingField; //Field offset: 0xC

	public Length maxSize
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public Length minSize
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public TextAutoSizeMode mode
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 3
		[CompilerGenerated]
		 set { } //Length: 3
	}

	public override bool Equals(TextAutoSize other) { }

	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[IsReadOnly]
	public Length get_maxSize() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Length get_minSize() { }

	[CompilerGenerated]
	[IsReadOnly]
	public TextAutoSizeMode get_mode() { }

	public virtual int GetHashCode() { }

	public static TextAutoSize None() { }

	public static bool op_Equality(TextAutoSize left, TextAutoSize right) { }

	public static bool op_Inequality(TextAutoSize left, TextAutoSize right) { }

	[CompilerGenerated]
	public void set_maxSize(Length value) { }

	[CompilerGenerated]
	public void set_minSize(Length value) { }

	[CompilerGenerated]
	public void set_mode(TextAutoSizeMode value) { }

}

