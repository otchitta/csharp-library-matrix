namespace Otchitta.Library.Matrix.Dsv;

/// <summary>
/// DSV利用読込格子基本情報です。
/// </summary>
public sealed class DsvReadableMatrixData : ReadableMatrixData {
	#region メンバー変数定義
	/// <summary>表題一覧</summary>
	private readonly DsvReadableColumnList columnList;
	/// <summary>要素一覧</summary>
	private readonly DsvReadableRecordList recordList;
	#endregion メンバー変数定義

	#region プロパティー定義
	/// <summary>
	/// 表題一覧を取得します。
	/// </summary>
	/// <value>表題一覧</value>
	public ReadableColumnList ColumnList {
		get => this.columnList;
	}
	/// <summary>
	/// 要素一覧を取得します。
	/// </summary>
	/// <value>要素一覧</value>
	public ReadableRecordList RecordList {
		get => this.recordList;
	}
	#endregion プロパティー定義

	#region 生成メソッド定義
	/// <summary>
	/// DSV利用読込格子基本情報を生成します。
	/// </summary>
	/// <param name="columnList">表題一覧</param>
	/// <param name="recordList">要素一覧</param>
	private DsvReadableMatrixData(DsvReadableColumnList columnList, DsvReadableRecordList recordList) {
		this.columnList = columnList;
		this.recordList = recordList;
	}
	#endregion 生成メソッド定義

	// public static DsvReadableMatrixData CreateData(System.IO.FileInfo source, Encoding encode, bool header) {
	// 	using var stream = source.Open(System.IO.FileMode.Open, System.IO.FileAccess.Read, System.IO.FileShare.Read);
	// 	using var reader = new System.IO.StreamReader(stream, encode);
	// 	if (header) {
	// 		// 表題ありである場合
	// 		var columnList = DsvReadableHelperCode.DecodeHead(reader, )
	// 	} else {
	// 		// 表題なしである場合
	// 	}
	// }
}
