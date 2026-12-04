namespace Otchitta.Library.Matrix.Dsv;

/// <summary>
/// DSV利用読込格子文字情報です。
/// </summary>
internal sealed class DsvReadableStringData : IReadOnlyList<char> {
	#region メンバー変数定義
	/// <summary>要素配列</summary>
	private readonly char[] source;
	/// <summary>要素個数</summary>
	private int length;
	#endregion メンバー変数定義

	#region プロパティー定義
	/// <summary>
	/// 要素個数を取得します。
	/// </summary>
	/// <value>要素個数</value>
	public int Count {
		get => this.length;
	}
	/// <summary>
	/// 要素情報を取得します。
	/// </summary>
	/// <param name="index">要素番号</param>
	/// <returns>要素情報</returns>
	public char this[int index] {
		get => GetData(index);
	}
	#endregion プロパティー定義

	#region 生成メソッド定義
	/// <summary>
	/// DSV利用読込格子文字情報を生成します。
	/// </summary>
	/// <param name="length">要素個数</param>
	public DsvReadableStringData(int length) {
		if (length <= 0) {
			throw new ArgumentOutOfRangeException(nameof(length), length, "Must be positive.");
		} else {
			this.source = new char[length];
			this.length = 0;
		}
	}
	#endregion 生成メソッド定義

	#region 公開メソッド定義：Add
	/// <summary>
	/// 要素情報を追加します。
	/// </summary>
	/// <param name="source">要素情報</param>
	public void Add(char source) {
		if (this.length < this.source.Length) {
			this.source[this.length] = source;
			this.length ++;
		} else {
			for (var index = 1; index < this.source.Length; index ++) {
				this.source[index - 1] = this.source[index];
			}
			this.source[^1] = source;
		}
	}
	#endregion 公開メソッド定義：Add

	#region 内部メソッド定義
	/// <summary>
	/// 要素情報を取得します。
	/// </summary>
	/// <param name="index">要素番号</param>
	/// <returns>要素情報</returns>
	private char GetData(int index) {
		if (index < 0 || this.length <= index) {
			// TODO メッセージを共通化
			throw new ArgumentOutOfRangeException(nameof(index), index, "Invalid index code.");
		} else {
			return this.source[index];
		}
	}
	#endregion 内部メソッド定義

	public ReadOnlySpan<char> AsSpan() {
		return (char[])this.source.Clone();
	}

	#region 実装メソッド定義:IEnumerator
	/// <summary>
	/// 反復処理を取得します。
	/// </summary>
	/// <returns>反復処理</returns>
	IEnumerator<char> IEnumerable<char>.GetEnumerator() {
		for (var index = 0; index < this.length; index ++) {
			yield return GetData(index);
		}
	}
	/// <summary>
	/// 反復処理を取得します。
	/// </summary>
	/// <returns>反復処理</returns>
	System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() {
		for (var index = 0; index < this.length; index ++) {
			yield return GetData(index);
		}
	}
	#endregion 実装メソッド定義:IEnumerator

	#region 継承メソッド定義
	/// <summary>
	/// 当該情報を表現文字列へ変換します。
	/// </summary>
	/// <returns>表現文字列</returns>
	public override string ToString() {
		return new string(this.source, 0, this.length);
	}
	#endregion 継承メソッド定義
}
