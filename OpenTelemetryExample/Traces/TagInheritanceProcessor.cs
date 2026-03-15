using OpenTelemetry;
using System.Diagnostics;

namespace OpenTelemetryExample.Traces;

public class TagInheritanceProcessor : BaseProcessor<Activity>
{
	// 自動で継承させたいタグのリスト（ここに Name などを登録）
	private static readonly HashSet<string> s_InheritTags =
	[
		"enduser.id",
		"tenant.id",      // 追加：どの顧客企業のアクセスかを全ログに引き継ぐ
		"session.id",     // 追加：ログインセッションごとの動きを追跡する
	];

	public override void OnStart(Activity activity)
	{
		// 親（呼び出し元）のアクティビティを取得
		var parent = activity.Parent;

		if (parent != null)
		{
			// 親が持っているタグをチェック
			foreach (var tag in parent.Tags)
			{
				// 継承リストに含まれているキーなら、自分（子）にもコピーする
				if (s_InheritTags.Contains(tag.Key))
				{
					activity.SetTag(tag.Key, tag.Value);
				}
			}
		}
	}
}
