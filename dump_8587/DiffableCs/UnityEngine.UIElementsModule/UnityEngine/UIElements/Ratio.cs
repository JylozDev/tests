namespace UnityEngine.UIElements;

[IsReadOnly]
public struct Ratio : IEquatable<Ratio>
{
	public class PropertyBag : ContainerPropertyBag<Ratio>
	{
		private class AutoProperty : Property<Ratio, Boolean>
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

			public AutoProperty() { }

			[CompilerGenerated]
			public virtual bool get_IsReadOnly() { }

			[CompilerGenerated]
			public virtual string get_Name() { }

			public virtual bool GetValue(ref Ratio container) { }

			public virtual void SetValue(ref Ratio container, bool value) { }

		}

		private class ValueProperty : Property<Ratio, Single>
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

			public ValueProperty() { }

			[CompilerGenerated]
			public virtual bool get_IsReadOnly() { }

			[CompilerGenerated]
			public virtual string get_Name() { }

			public virtual float GetValue(ref Ratio container) { }

			public virtual void SetValue(ref Ratio container, float value) { }

		}


		public PropertyBag() { }

	}

	private readonly float m_Value; //Field offset: 0x0

	public float value
	{
		 get { } //Length: 523
	}

	public Ratio(float value) { }

	public override bool Equals(Ratio other) { }

	public virtual bool Equals(object obj) { }

	public float get_value() { }

	public virtual int GetHashCode() { }

	public bool IsAuto() { }

	public static bool op_Equality(Ratio lhs, Ratio rhs) { }

	public static Ratio op_Implicit(float value) { }

	public static float op_Implicit(Ratio value) { }

	public static bool op_Inequality(Ratio lhs, Ratio rhs) { }

	public virtual string ToString() { }

}

