namespace Otchitta.Library.Matrix.Dsv;

/// <summary>
/// DSV利用読込格子補助関数です。
/// </summary>
internal static class DsvReadableHelperCode {
	#region 内部メソッド定義：UpdateData/AcceptData
	/// <summary>
	/// 分割情報を更新します。
	/// </summary>
	/// <param name="source">分割情報</param>
	/// <param name="choose">読込情報</param>
	private static void UpdateData(char[] source, char choose) {
		for (var index = 1; index < source.Length; index ++) {
			source[index - 1] = source[index];
		}
		source[^1] = choose;
	}
	/// <summary>
	/// 分割情報を判定します。
	/// </summary>
	/// <param name="value1"></param>
	/// <param name="value2"></param>
	/// <returns></returns>
	private static bool AcceptData(char[] value1, string value2) {
		for (var index = 0; index < value1.Length; index ++) {
			if (value1[index] != value2[index]) return false;
		}
		return true;
	}
	/// <summary>
	/// 読込処理を実行します。
	/// </summary>
	/// <param name="source">読込処理</param>
	/// <param name="result">読込結果</param>
	/// <returns>読込途中である場合、<c>True</c>を返却</returns>
	private static bool InvokeData(Func<int> source, out char result) {
		var choose = source();
		if (choose < 0) {
			// 読込終端である場合
			result = default;
			return false;
		} else {
			// 読込途中である場合
			result = (char)choose;
			return true;
		}
	}
	/// <summary>
	/// 要素情報を判定します。
	/// </summary>
	/// <param name="source">読込情報</param>
	/// <param name="search">改行文字</param>
	/// <returns>分割情報となった場合、<c>True</c>を返却</returns>
	private static bool AcceptData(StringBuilder source, string search) {
		if (source.Length < search.Length) {
			return false;
		} else {
			for (var index = 0; index < search.Length; index ++) {
				var offset = source.Length - search.Length + index;
				if (source[offset] != search[index]) {
					return false;
				}
			}
			return true;
		}
	}
	#endregion 内部メソッド定義：UpdateData/AcceptData

	#region 内部メソッド定義：DecodeText/DecodeItem/DecodeLine
	/// <summary>
	/// 文字情報へ復号します。
	/// </summary>
	/// <param name="source">読込情報</param>
	/// <param name="escape">回避文字</param>
	/// <returns>文字情報</returns>
	/// <exception cref="Common.Service.Dsv.DsvServiceException"></exception>
	private static string DecodeText(ReadOnlySpan<char> source, char escape) {
		var result = new StringBuilder();
		var before = -1;
		for (var index = 0; index < source.Length; index ++) {
			var choose = source[index];
			if (before != escape) {
				result.Append(choose);
				before = choose;
			} else if (choose == escape) {
				before = -1;
			} else {
				throw new Common.Service.Dsv.DsvServiceException("Must be non duplicated escape.", ("source", source.ToString()), ("escape", escape));
			}
		}
		if (before == escape) {
			throw new Common.Service.Dsv.DsvServiceException("Must be non duplicated escape.", ("source", source.ToString()), ("escape", escape));
		} else {
			return result.ToString();
		}
	}
	/// <summary>
	/// 項目情報へ復号します。
	/// </summary>
	/// <param name="source">読込情報</param>
	/// <param name="escape">回避文字</param>
	/// <returns>項目情報</returns>
	private static string? DecodeItem(ReadOnlySpan<char> source, char escape) {
		return source.Length switch {
			0 => null,
			1 => DecodeText(source, escape),
			_ => DecodeText((source[0] == escape && source[^1] == escape) ? source[1..^1] : source, escape),
		};
	}
	/// <summary>
	/// 要素情報へ復号します。
	/// </summary>
	/// <param name="source">読込情報</param>
	/// <param name="escape">回避文字</param>
	/// <param name="marker">分割文字</param>
	/// <returns>要素情報</returns>
	private static DsvReadableRecordData DecodeLine(ReadOnlySpan<char> source, char escape, char marker) {
		var offset = 0;
		var ignore = false;
		var result = new List<string?>();
		for (var index = 0; index < source.Length; index ++) {
			var choose = source[index];
			if (choose == escape) {
				// 回避文字である場合：状態反転
				ignore = !ignore;
			} else if (ignore) {
				// 除外状態である場合：処理なし
			} else if (choose == marker) {
				// 分割文字である場合：項目構築
				result.Add(DecodeItem(source[offset..index], escape));
				offset = index + 1;
			} else {
				// 上記以外である場合：処理なし
			}
		}
		if (offset < source.Length) {
			result.Add(DecodeItem(source[offset..], escape));
		}
		return new ([.. result]);
	}
	#endregion 内部メソッド定義：DecodeText/DecodeItem/DecodeLine

	#region 公開メソッド定義：DecodeData/DecodeFile
	/// <summary>
	/// 要素一覧へ復号します。
	/// </summary>
	/// <param name="source">読込情報</param>
	/// <param name="escape">回避文字</param>
	/// <param name="marker">分割文字</param>
	/// <param name="anchor">改行文字</param>
	/// <returns>要素一覧</returns>
	public static DsvReadableRecordList DecodeData(ReadOnlySpan<char> source, char escape, char marker, string anchor) {
		var ignore = false;
		var values = new char[anchor.Length];
		var offset = 0;
		var result = new List<DsvReadableRecordData>();
		for (var index = 0; index < source.Length; index ++) {
			var choose = source[index];
			UpdateData(values, choose);
			if (choose == escape) {
				// 回避文字である場合：状態反転
				ignore = !ignore;
			} else if (ignore) {
				// 除外状態である場合：処理なし
			} else if (AcceptData(values, anchor)) {
				// 分割文字である場合：要素構築
				result.Add(DecodeLine(source.Slice(offset, index - offset - anchor.Length + 1), escape, marker));
				offset = index + 1;
			} else {
				// 上記以外である場合：処理なし
			}
		}
		if (offset < source.Length) {
			result.Add(DecodeLine(source[offset..], escape, marker));
		}
		return new ([.. result]);
	}
	// /// <summary>
	// /// 表題一覧へ復号します。
	// /// </summary>
	// /// <param name="source">読込処理</param>
	// /// <param name="escape">回避文字</param>
	// /// <param name="marker">分割文字</param>
	// /// <param name="anchor">改行文字</param>
	// /// <returns>表題一覧</returns>
	// public static DsvReadableColumnList DecodeHead(Func<int> source, char escape, char marker, string anchor) {
















	// 	var ignore = false;
	// 	var buffer = new StringBuilder();
	// 	var result = new List<string>();
	// 	while (true) {
	// 		if (InvokeData(source, out var choose) == false) {
	// 			// 読込終端である場合：処理終了
	// 			break;
	// 		} else {
	// 			buffer.Append(choose);
	// 			if (choose == escape) {
	// 				// 回避文字である場合：状態反転
	// 				ignore = !ignore;
	// 			} else if (ignore) {
	// 				// 回避状態である場合：処理なし
	// 			} else if (AcceptData(buffer, anchor)) {
	// 				// 要素区切である場合：要素追加
	// 				buffer.Length -= anchor.Length;
	// 				result.Add(DecodeLine(buffer.ToString(), escape, marker));
	// 				buffer.Clear();
	// 			}
	// 		}
	// 	}
	// 	if (0 < buffer.Length) {
	// 		result.Add(DecodeLine(buffer.ToString(), escape, marker));
	// 	}
	// 	return new ([.. result]);
	// }
	/// <summary>
	/// 要素一覧へ復号します。
	/// </summary>
	/// <param name="source">読込処理</param>
	/// <param name="escape">回避文字</param>
	/// <param name="marker">分割文字</param>
	/// <param name="anchor">改行文字</param>
	/// <returns>要素一覧</returns>
	public static DsvReadableRecordList DecodeData(Func<int> source, char escape, char marker, string anchor) {
		var ignore = false;
		var buffer = new StringBuilder();
		var result = new List<DsvReadableRecordData>();
		while (true) {
			if (InvokeData(source, out var choose) == false) {
				// 読込終端である場合：処理終了
				break;
			} else {
				buffer.Append(choose);
				if (choose == escape) {
					// 回避文字である場合：状態反転
					ignore = !ignore;
				} else if (ignore) {
					// 回避状態である場合：処理なし
				} else if (AcceptData(buffer, anchor)) {
					// 要素区切である場合：要素追加
					buffer.Length -= anchor.Length;
					result.Add(DecodeLine(buffer.ToString(), escape, marker));
					buffer.Clear();
				}
			}
		}
		if (0 < buffer.Length) {
			result.Add(DecodeLine(buffer.ToString(), escape, marker));
		}
		return new ([.. result]);
	}
	/// <summary>
	/// 要素一覧へ復号します。
	/// </summary>
	/// <param name="source">読込処理</param>
	/// <param name="escape">回避文字</param>
	/// <param name="marker">分割文字</param>
	/// <param name="anchor">改行文字</param>
	/// <returns>要素一覧</returns>
	public static DsvReadableRecordList DecodeData(System.IO.TextReader source, char escape, char marker, string anchor) {
		return DecodeData(source.Read, escape, marker, anchor);
	}
	/// <summary>
	/// 要素一覧へ復号します。
	/// </summary>
	/// <param name="source">読込処理</param>
	/// <param name="encode">変換処理</param>
	/// <param name="escape">回避文字</param>
	/// <param name="marker">分割文字</param>
	/// <param name="anchor">改行文字</param>
	/// <returns>要素一覧</returns>
	public static DsvReadableRecordList DecodeData(System.IO.Stream source, Encoding encode, char escape, char marker, string anchor) {
		using var reader = new System.IO.StreamReader(source, encode);
		return DecodeData(reader, escape, marker, anchor);
	}
	/// <summary>
	/// 要素一覧へ復号します。
	/// </summary>
	/// <param name="source">読込位置</param>
	/// <param name="encode">変換処理</param>
	/// <param name="escape">回避文字</param>
	/// <param name="marker">分割文字</param>
	/// <param name="anchor">改行文字</param>
	/// <returns>要素一覧</returns>
	public static DsvReadableRecordList DecodeFile(System.IO.FileInfo source, Encoding encode, char escape, char marker, string anchor) {
		using var stream = source.Open(System.IO.FileMode.Open, System.IO.FileAccess.Read, System.IO.FileShare.Read);
		return DecodeData(stream, encode, escape, marker, anchor);
	}
	#endregion 公開メソッド定義：DecodeData/DecodeFile
}
