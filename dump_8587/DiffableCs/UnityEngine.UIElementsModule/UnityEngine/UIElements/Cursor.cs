namespace UnityEngine.UIElements;

public struct Cursor : IEquatable<Cursor>
{
	public class PropertyBag : ContainerPropertyBag<Cursor>
	{
		private class DefaultCursorIdProperty : Property<Cursor, Int32>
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

			public DefaultCursorIdProperty() { }

			[CompilerGenerated]
			public virtual bool get_IsReadOnly() { }

			[CompilerGenerated]
			public virtual string get_Name() { }

			public virtual int GetValue(ref Cursor container) { }

			public virtual void SetValue(ref Cursor container, int value) { }

		}

		private class HotspotProperty : Property<Cursor, Vector2>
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

			public HotspotProperty() { }

			[CompilerGenerated]
			public virtual bool get_IsReadOnly() { }

			[CompilerGenerated]
			public virtual string get_Name() { }

			public virtual Vector2 GetValue(ref Cursor container) { }

			public virtual void SetValue(ref Cursor container, Vector2 value) { }

		}

		private class TextureProperty : Property<Cursor, Texture2D>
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

			public TextureProperty() { }

			[CompilerGenerated]
			public virtual bool get_IsReadOnly() { }

			[CompilerGenerated]
			public virtual string get_Name() { }

			public virtual Texture2D GetValue(ref Cursor container) { }

			public virtual void SetValue(ref Cursor container, Texture2D value) { }

		}


		public PropertyBag() { }

	}

	[SerializeField]
	private Texture2D m_Texture; //Field offset: 0x0
	[SerializeField]
	private Vector2 m_Hotspot; //Field offset: 0x8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private int <defaultCursorId>k__BackingField; //Field offset: 0x10

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal int defaultCursorId
	{
		[CompilerGenerated]
		[IsReadOnly]
		internal get { } //Length: 95
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	public Vector2 hotspot
	{
		 get { } //Length: 19
		 set { } //Length: 5
	}

	public Texture2D texture
	{
		 get { } //Length: 4
		 set { } //Length: 8
	}

	public virtual bool Equals(object obj) { }

	public override bool Equals(Cursor other) { }

	[CompilerGenerated]
	[IsReadOnly]
	internal int get_defaultCursorId() { }

	public Vector2 get_hotspot() { }

	public Texture2D get_texture() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(Cursor style1, Cursor style2) { }

	[CompilerGenerated]
	internal void set_defaultCursorId(int value) { }

	public void set_hotspot(Vector2 value) { }

	public void set_texture(Texture2D value) { }

	public virtual string ToString() { }

}

