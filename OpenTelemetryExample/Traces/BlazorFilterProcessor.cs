using OpenTelemetry;
using System.Diagnostics;

namespace OpenTelemetryExample.Traces;

public class BlazorFilterProcessor : BaseProcessor<Activity>
{
	public override void OnEnd(Activity activity)
	{
		// 1. パス情報を取得
		var path = activity.GetTagItem("url.path") as string ?? activity.GetTagItem("http.target") as string;

		// 2. Blazorの内部通信や静的ファイルかどうかを判定するフラグ
		bool isBlazorNoise = false;

		// 名前による判定
		if (activity.DisplayName.Contains("ComponentHub", StringComparison.OrdinalIgnoreCase) ||
			activity.DisplayName.Contains("OnConnectedAsync", StringComparison.OrdinalIgnoreCase) ||
			activity.DisplayName.Contains("OnDisconnectedAsync", StringComparison.OrdinalIgnoreCase) ||
			activity.Source.Name.StartsWith("Microsoft.AspNetCore.Components") ||
			activity.DisplayName.StartsWith("Circuit", StringComparison.OrdinalIgnoreCase))
		{
			isBlazorNoise = true;
		}

		// パスによる判定
		if (!string.IsNullOrEmpty(path))
		{
			if (path.Contains("/_blazor/", StringComparison.OrdinalIgnoreCase) ||
				path.Contains("/_content/", StringComparison.OrdinalIgnoreCase) ||
				path.Contains("/_blazor/initializers/", StringComparison.OrdinalIgnoreCase) ||
				path.Contains("/js/", StringComparison.OrdinalIgnoreCase) ||
				path.Contains("/css/", StringComparison.OrdinalIgnoreCase))
			{
				isBlazorNoise = true;
			}
		}

		// 3. ノイズと判定された場合の処理
		if (isBlazorNoise)
		{
			// 裏側通信だと分かる名前に変更する
			// もしパスが取得できていれば、パス名を名前に含める
			var displayName = !string.IsNullOrEmpty(path) ? path : activity.DisplayName;
			activity.DisplayName = $"[Blazor Background] {displayName}";

			// Azure Monitorのクエリ（KQL）で後から一括除外・検索しやすいように専用のタグを付与
			activity.SetTag("category", "blazor_internal");
		}
	}
}
