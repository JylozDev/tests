namespace Mono.Data.Sqlite;

internal static class UnsafeNativeMethods
{

	internal static IntPtr sqlite3_aggregate_context(IntPtr context, int nBytes) { }

	internal static int sqlite3_bind_blob(IntPtr stmt, int index, Byte[] value, int nSize, IntPtr nTransient) { }

	internal static int sqlite3_bind_double(IntPtr stmt, int index, double value) { }

	internal static int sqlite3_bind_int(IntPtr stmt, int index, int value) { }

	internal static int sqlite3_bind_int64(IntPtr stmt, int index, long value) { }

	internal static int sqlite3_bind_null(IntPtr stmt, int index) { }

	internal static int sqlite3_bind_parameter_count(IntPtr stmt) { }

	internal static IntPtr sqlite3_bind_parameter_name(IntPtr stmt, int index) { }

	internal static int sqlite3_bind_text(IntPtr stmt, int index, Byte[] value, int nlen, IntPtr pvReserved) { }

	internal static int sqlite3_bind_text16(IntPtr stmt, int index, string value, int nlen, IntPtr pvReserved) { }

	internal static int sqlite3_busy_timeout(IntPtr db, int ms) { }

	internal static int sqlite3_changes(IntPtr db) { }

	internal static int sqlite3_close(IntPtr db) { }

	internal static IntPtr sqlite3_column_blob(IntPtr stmt, int index) { }

	internal static int sqlite3_column_bytes(IntPtr stmt, int index) { }

	internal static int sqlite3_column_count(IntPtr stmt) { }

	internal static IntPtr sqlite3_column_database_name(IntPtr stmt, int index) { }

	internal static IntPtr sqlite3_column_database_name16(IntPtr stmt, int index) { }

	internal static IntPtr sqlite3_column_decltype(IntPtr stmt, int index) { }

	internal static double sqlite3_column_double(IntPtr stmt, int index) { }

	internal static int sqlite3_column_int(IntPtr stmt, int index) { }

	internal static long sqlite3_column_int64(IntPtr stmt, int index) { }

	internal static IntPtr sqlite3_column_name(IntPtr stmt, int index) { }

	internal static IntPtr sqlite3_column_name16(IntPtr stmt, int index) { }

	internal static IntPtr sqlite3_column_origin_name(IntPtr stmt, int index) { }

	internal static IntPtr sqlite3_column_origin_name16(IntPtr stmt, int index) { }

	internal static IntPtr sqlite3_column_table_name(IntPtr stmt, int index) { }

	internal static IntPtr sqlite3_column_table_name16(IntPtr stmt, int index) { }

	internal static IntPtr sqlite3_column_text(IntPtr stmt, int index) { }

	internal static IntPtr sqlite3_column_text16(IntPtr stmt, int index) { }

	internal static TypeAffinity sqlite3_column_type(IntPtr stmt, int index) { }

	internal static IntPtr sqlite3_commit_hook(IntPtr db, SQLiteCommitCallback func, IntPtr pvUser) { }

	internal static int sqlite3_create_collation(IntPtr db, Byte[] strName, int nType, IntPtr pvUser, SQLiteCollation func) { }

	internal static int sqlite3_create_function(IntPtr db, Byte[] strName, int nArgs, int nType, IntPtr pvUser, SQLiteCallback func, SQLiteCallback fstep, SQLiteFinalCallback ffinal) { }

	internal static IntPtr sqlite3_errmsg(IntPtr db) { }

	internal static int sqlite3_exec(IntPtr db, Byte[] strSql, IntPtr pvCallback, IntPtr pvParam, out IntPtr errMsg) { }

	internal static int sqlite3_finalize(IntPtr stmt) { }

	internal static int sqlite3_key(IntPtr db, Byte[] key, int keylen) { }

	internal static IntPtr sqlite3_libversion() { }

	internal static IntPtr sqlite3_next_stmt(IntPtr db, IntPtr stmt) { }

	internal static int sqlite3_open(Byte[] utf8Filename, out IntPtr db) { }

	internal static int sqlite3_open_v2(Byte[] utf8Filename, out IntPtr db, int flags, IntPtr vfs) { }

	internal static int sqlite3_open16(string fileName, out IntPtr db) { }

	internal static int sqlite3_prepare(IntPtr db, IntPtr pSql, int nBytes, out IntPtr stmt, out IntPtr ptrRemain) { }

	internal static int sqlite3_reset(IntPtr stmt) { }

	internal static void sqlite3_result_blob(IntPtr context, Byte[] value, int nSize, IntPtr pvReserved) { }

	internal static void sqlite3_result_double(IntPtr context, double value) { }

	internal static void sqlite3_result_error(IntPtr context, Byte[] strErr, int nLen) { }

	internal static void sqlite3_result_error16(IntPtr context, string strName, int nLen) { }

	internal static void sqlite3_result_int64(IntPtr context, long value) { }

	internal static void sqlite3_result_null(IntPtr context) { }

	internal static void sqlite3_result_text(IntPtr context, Byte[] value, int nLen, IntPtr pvReserved) { }

	internal static void sqlite3_result_text16(IntPtr context, string strName, int nLen, IntPtr pvReserved) { }

	internal static IntPtr sqlite3_rollback_hook(IntPtr db, SQLiteRollbackCallback func, IntPtr pvUser) { }

	internal static int sqlite3_step(IntPtr stmt) { }

	internal static int sqlite3_table_column_metadata(IntPtr db, Byte[] dbName, Byte[] tblName, Byte[] colName, out IntPtr ptrDataType, out IntPtr ptrCollSeq, out int notNull, out int primaryKey, out int autoInc) { }

	internal static IntPtr sqlite3_update_hook(IntPtr db, SQLiteUpdateCallback func, IntPtr pvUser) { }

	internal static IntPtr sqlite3_value_blob(IntPtr p) { }

	internal static int sqlite3_value_bytes(IntPtr p) { }

	internal static double sqlite3_value_double(IntPtr p) { }

	internal static long sqlite3_value_int64(IntPtr p) { }

	internal static IntPtr sqlite3_value_text(IntPtr p) { }

	internal static IntPtr sqlite3_value_text16(IntPtr p) { }

	internal static TypeAffinity sqlite3_value_type(IntPtr p) { }

}

