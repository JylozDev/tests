namespace Game.Shared.Models;

public class PersonalNotificationModel
{
	public class Buff : Notification, IEquatable<Buff>
	{
		[CompilerGenerated]
		private readonly string <Text>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly Sprite <Sprite>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private readonly float <Bonus>k__BackingField; //Field offset: 0x20

		public float Bonus
		{
			[CompilerGenerated]
			 get { } //Length: 6
			[CompilerGenerated]
			 set { } //Length: 6
		}

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public Sprite Sprite
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public string Text
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public Buff(string Text, Sprite Sprite, float Bonus) { }

		[CompilerGenerated]
		protected Buff(Buff original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual Notification <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out string Text, out Sprite Sprite, out float Bonus) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(Notification other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Buff other) { }

		[CompilerGenerated]
		public float get_Bonus() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public Sprite get_Sprite() { }

		[CompilerGenerated]
		public string get_Text() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Buff left, Buff right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Buff left, Buff right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Bonus(float value) { }

		[CompilerGenerated]
		public void set_Sprite(Sprite value) { }

		[CompilerGenerated]
		public void set_Text(string value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	public class Message : Notification, IEquatable<Message>
	{
		[CompilerGenerated]
		private readonly string <Text>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly PersonalNotificationLayer <Layer>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private readonly PersonalNotificationType <Type>k__BackingField; //Field offset: 0x1C

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public PersonalNotificationLayer Layer
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public string Text
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public PersonalNotificationType Type
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public Message(string Text, PersonalNotificationLayer Layer, PersonalNotificationType Type) { }

		[CompilerGenerated]
		protected Message(Message original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual Notification <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out string Text, out PersonalNotificationLayer Layer, out PersonalNotificationType Type) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(Notification other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Message other) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public PersonalNotificationLayer get_Layer() { }

		[CompilerGenerated]
		public string get_Text() { }

		[CompilerGenerated]
		public PersonalNotificationType get_Type() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Message left, Message right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Message left, Message right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Layer(PersonalNotificationLayer value) { }

		[CompilerGenerated]
		public void set_Text(string value) { }

		[CompilerGenerated]
		public void set_Type(PersonalNotificationType value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[Nullable(0)]
	[NullableContext(1)]
	public class Notification : IEquatable<Notification>
	{

		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			 get { } //Length: 77
		}

		[CompilerGenerated]
		protected Notification(Notification original) { }

		public Notification() { }

		[CompilerGenerated]
		public override Notification <Clone>$() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(Notification other) { }

		[CompilerGenerated]
		protected override Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(Notification left, Notification right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(Notification left, Notification right) { }

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public virtual string ToString() { }

	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Id", "Notify"})]
	private readonly Queue<ValueTuple`2<PersonalNotificationActionIds, Notification>> _messages; //Field offset: 0x10
	private PersonalNotificationActionIds _lastId; //Field offset: 0x18

	public PersonalNotificationModel() { }

	public void Clear() { }

	internal ValueTuple<PersonalNotificationActionIds, Notification> Dequeue() { }

	public void Enqueue(string text, PersonalNotificationLayer layer, PersonalNotificationType type = 0, PersonalNotificationActionIds id = 0) { }

	public void Enqueue(string text, Sprite sprite, float bonus, PersonalNotificationActionIds id = 0) { }

	internal bool IsEmpty() { }

	internal ValueTuple<PersonalNotificationActionIds, Notification> Peek() { }

	private void TryEnqueue(PersonalNotificationActionIds id, Notification notification) { }

}

