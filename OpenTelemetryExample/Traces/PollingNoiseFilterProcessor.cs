using OpenTelemetry;
using System.Diagnostics;

namespace OpenTelemetryExample.Traces;

public class PollingNoiseFilterProcessor : BaseProcessor<Activity>
{
	public override void OnEnd(Activity activity)
	{
		// 1. 自分自身のアクティビティをチェック
		var noChangeTag = activity.GetTagItem("polling.no_change") as string;
		if (noChangeTag == "true")
		{
			// 「変更なし」のタグが付いていれば記録フラグを外す（破棄する）
			activity.ActivityTraceFlags &= ~ActivityTraceFlags.Recorded;
			return;
		}

		// 2. 親のアクティビティをチェック
		// ポーリング処理の中で MySqlConnector が自動生成した DB通信トレース 等を消すため、
		// 親（ポーリング本体）が破棄対象なら、その子供もすべて破棄します。
		var parent = activity.Parent;
		if (parent != null)
		{
			var parentNoChangeTag = parent.GetTagItem("polling.no_change") as string;
			if (parentNoChangeTag == "true")
			{
				activity.ActivityTraceFlags &= ~ActivityTraceFlags.Recorded;
			}
		}
	}
}
