namespace Mono.Data.Sqlite;

internal struct SQLiteTypeNames
{
	internal string typeName; //Field offset: 0x0
	internal DbType dataType; //Field offset: 0x8

	internal SQLiteTypeNames(string newtypeName, DbType newdataType) { }

}

