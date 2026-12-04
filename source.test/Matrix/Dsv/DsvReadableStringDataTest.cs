namespace Otchitta.Library.Matrix.Dsv;

/// <summary>
/// DSV利用読込格子文字情報検証です。
/// </summary>
public class DsvReadableStringDataTest {
	#region 内部メソッド定義：CreateList
	/// <summary>
	/// 要素配列を変換します。
	/// </summary>
	/// <typeparam name="TValue">要素種別</typeparam>
	/// <param name="sourceList">要素一覧</param>
	/// <returns>共通配列</returns>
	private static object?[] CreateList<TValue>(TValue[] sourceList) {
		var result = new object?[sourceList.Length];
		for (var index = 0; index < result.Length; index ++) {
			result[index] = sourceList[index];
		}
		return result;
	}
	#endregion 内部メソッド定義：CreateList

	#region 内部メソッド定義：AssertList
	/// <summary>
	/// <see cref="System.Collections.IEnumerable"/>を検証します。
	/// </summary>
	/// <param name="sourceList">反復処理</param>
	/// <param name="expectList">想定配列</param>
	private static void AssertList(System.Collections.IEnumerable sourceList, params object?[] expectList) {
		var choose = sourceList.GetEnumerator();
		var offset = 0;
		while (choose.MoveNext()) {
			Assert.That(choose.Current, Is.EqualTo(expectList[offset ++]));
		}
		Assert.That(offset, Is.EqualTo(expectList.Length));
	}
	/// <summary>
	/// 要素一覧を生成します。
	/// </summary>
	/// <typeparam name="TValue">要素種別</typeparam>
	/// <param name="sourceList">反復処理</param>
	/// <param name="expectList">想定配列</param>
	private static void AssertList<TValue>(IEnumerable<TValue> sourceList, params TValue[] expectList) {
		using var choose = sourceList.GetEnumerator();
		var offset = 0;
		while (choose.MoveNext()) {
			Assert.That(choose.Current, Is.EqualTo(expectList[offset ++]));
		}
		Assert.That(offset, Is.EqualTo(expectList.Length));
		AssertList(sourceList, CreateList(expectList));
	}
	/// <summary>
	/// 要素一覧を検証します。
	/// </summary>
	/// <typeparam name="TValue">要素種別</typeparam>
	/// <param name="sourceList">要素情報</param>
	/// <param name="expectList">想定配列</param>
	private static void AssertList<TValue>(IReadOnlyList<TValue> sourceList, params TValue[] expectList) {
		Assert.That(sourceList, Has.Count.EqualTo(expectList.Length));
		for (var index = 0; index < expectList.Length; index ++) {
			Assert.That(sourceList[index], Is.EqualTo(expectList[index]));
		}
		AssertList((IEnumerable<TValue>)sourceList, expectList);
	}
	#endregion 内部メソッド定義：AssertList

	#region 検証メソッド定義：CreateDataTest
	/// <summary>
	/// <see cref="DsvReadableStringData(int)" />検証です。
	/// </summary>
	[TestFixture]
	public class CreateDataTest {
		/// <summary>
		/// 成功処理を検証します。
		/// </summary>
		[Test]
		public void Success01() {
			var source = new DsvReadableStringData(3);
			Assert.Multiple(() => {
				AssertList(source);
				source.Add('A');
				AssertList(source, 'A');
				source.Add('B');
				AssertList(source, 'A', 'B');
				source.Add('C');
				AssertList(source, 'A', 'B', 'C');
				source.Add('D');
				AssertList(source, 'B', 'C', 'D');
			});
		}
		/// <summary>
		/// 失敗処理を検証します。
		/// </summary>
		[Test]
		public void Failure01() {
			var result = Assert.Throws<ArgumentOutOfRangeException>(() => new DsvReadableStringData(-1));
			Assert.That(result.Message, Is.EqualTo("Must be positive. (Parameter 'length')\r\nActual value was -1."));
		}
	}
	#endregion 検証メソッド定義：CreateDataTest
}
