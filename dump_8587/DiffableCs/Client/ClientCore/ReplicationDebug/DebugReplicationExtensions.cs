namespace ClientCore.ReplicationDebug;

[Extension]
public static class DebugReplicationExtensions
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public IDataModel dataModel; //Field offset: 0x10
		public IBinaryReadStream stream; //Field offset: 0x18
		public long tickIndex; //Field offset: 0x20

		public <>c__DisplayClass3_0() { }

		internal void <DebugFrom>g__ReadAction|0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public IDataModel dataModel; //Field offset: 0x10
		public IBinaryReadStream stream; //Field offset: 0x18
		public bool hasUpdate; //Field offset: 0x20
		public long fromTickIndex; //Field offset: 0x28
		public long toTickIndex; //Field offset: 0x30
		public bool forceRevert; //Field offset: 0x38

		public <>c__DisplayClass5_0() { }

		internal void <DebugUpdate>g__ReadAction|0() { }

	}

	private const string _readTypeWhole = "whole"; //Field offset: 0x0
	private const string _readTypeDiff = "diff"; //Field offset: 0x0

	private static void DebugFrom(IDataModel dataModel, IBinaryReadStream stream, long tickIndex, DebugBattleReplicationModel debugBattleReplicationModel) { }

	private static void DebugRead(string readType, Action readAction, IDataModel dataModel, IBinaryReadStream stream, ReplicationSequencesModel replicationSequencesModel) { }

	private static void DebugUpdate(IDataModel dataModel, IBinaryReadStream stream, bool hasUpdate, long fromTickIndex, long toTickIndex, bool forceRevert, DebugBattleReplicationModel debugBattleReplicationModel) { }

	[Extension]
	public static void From(IDataModel dataModel, IBinaryReadStream stream, long tickIndex, DebugBattleReplicationModel debugBattleReplicationModel) { }

	[Extension]
	public static void Update(IDataModel dataModel, IBinaryReadStream stream, bool hasUpdate, long fromTickIndex, long toTickIndex, bool forceRevert, DebugBattleReplicationModel debugBattleReplicationModel) { }

}

