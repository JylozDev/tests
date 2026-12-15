namespace Game.Global.Chat;

public class PrivateChatContactsViewUpdater : IUpdater
{
	private class Comparer : IComparer<PrivateChannel>
	{
		[CompilerGenerated]
		private static readonly Comparer <Instance>k__BackingField; //Field offset: 0x0

		public static Comparer Instance
		{
			[CompilerGenerated]
			 get { } //Length: 78
		}

		private static Comparer() { }

		public Comparer() { }

		public override int Compare(PrivateChannel x, PrivateChannel y) { }

		[CompilerGenerated]
		public static Comparer get_Instance() { }

		private static long GetLastMessageTimestamp(PrivateChannel privateChannel) { }

	}

	private readonly ChatDialogView _chatDialogView; //Field offset: 0x10
	private readonly UserColorViewDescriptions _userColorViewDescriptions; //Field offset: 0x18
	private readonly PrivateChatChannelsModel _privatesModel; //Field offset: 0x20
	private readonly List<PrivateChannel> _order; //Field offset: 0x28
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"privateChannel", "view", "lastTs"})]
	private readonly Dictionary<Int64, ValueTuple`3<PrivateChannel, IDisposableContent`1<PrivateChatContactView>, Int64>> _views; //Field offset: 0x30
	private readonly List<Int64> _toRemove; //Field offset: 0x38
	private readonly IComponentInstantiateContent<PrivateChatContactView> _contactTemplate; //Field offset: 0x40
	private readonly ClickableItemsModel<PrivateChannel> _clickableChannels; //Field offset: 0x48

	public PrivateChatContactsViewUpdater(ChatDialogView chatDialogView, UserColorViewDescriptions userColorViewDescriptions, PrivateChatChannelsModel privatesModel, IComponentInstantiateContent<PrivateChatContactView> contactTemplate, ClickableItemsModel<PrivateChannel> clickableChannels, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__8_0() { }

	public override void Update() { }

}

