using OpenTelemetry;
using System.Diagnostics;

namespace OpenTelemetryExample.Traces;

public class HealthCheckFilterProcessor : BaseProcessor<Activity>
{
	public override void OnEnd(Activity activity)
	{
		// サーバーへのリクエスト以外は無視（無駄なチェックをしない）
		if (activity.Kind != ActivityKind.Server) { return; }

		// HealthCheckFilterProcessor.cs の OnEnd メソッド内
		var urlPath = activity.GetTagItem("url.path") as string;

		if (!string.IsNullOrEmpty(urlPath))
		{
			// ヘルスチェックを除外
			if (urlPath.Contains("health", StringComparison.OrdinalIgnoreCase))
			{
				activity.ActivityTraceFlags &= ~ActivityTraceFlags.Recorded;
				return;
			}

			// 追加例：Swagger（API仕様書）の画面アクセスをログから消したい場合
			if (urlPath.Contains("swagger", StringComparison.OrdinalIgnoreCase))
			{
				activity.ActivityTraceFlags &= ~ActivityTraceFlags.Recorded;
				return;
			}

			// 追加例：ファビコンの取得リクエストを消したい場合
			if (urlPath.Contains("favicon.ico", StringComparison.OrdinalIgnoreCase))
			{
				activity.ActivityTraceFlags &= ~ActivityTraceFlags.Recorded;
				return;
			}
		}
	}
}
