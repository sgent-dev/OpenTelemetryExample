using Microsoft.AspNetCore.Mvc;
using OpenTelemetryExample.Traces;
using System.Diagnostics;

namespace OpenTelemetryExample.Controllers;

public partial class HomeController(ILogger<HomeController> logger) : Controller
{
	// [LoggerMessage] 属性を使って、高速なログ出力専用のメソッドを定義する
	// EventId はログの種類ごとに一意の数字を割り当てます
	// logger.LogInformation("ユーザーデータの取得を開始します。UserId: {UserId}", userId); と同等のログ出力が可能になります
	// logger.LogInformationだと内部でboxingが発生する可能性がありますが、[LoggerMessage] を使うとこのオーバーヘッドを回避できます
	[LoggerMessage(
		EventId = 1,
		Level = LogLevel.Information,
		Message = "ユーザーデータの取得を開始します。UserId: {UserId}")]
	private partial void LogUserDataFetchStarted(int userId);

	[LoggerMessage(
		EventId = 2,
		Level = LogLevel.Warning,
		Message = "ポーリング処理が実行されましたが、トレースは記録されません。")]
	private partial void LogPollingExecuted();

	[LoggerMessage(
		EventId = 3,
		Level = LogLevel.Information,
		Message = "ポーリング処理で変更を検知しました。対象件数: {Count}件")]
	private partial void LogPollingChangesDetected(int count);

	public async Task<IActionResult> Index()
	{
		int testUserId = 12345;
		LogUserDataFetchStarted(testUserId);

		// 「ユーザー登録フロー」全体を計測する
		using var activity = AppDiagnostics.UserRegistration.StartActivity("ProcessUserRegistration");

		if (activity != null)
		{
			// ここで enduser.id をセットすると、TagInheritanceProcessor の働きにより、
			// この後実行される MySqlConnector の通信ログにもこのユーザーIDがコピーされます！
			activity.SetTag("enduser.id", $"user_{testUserId}");
			activity.SetTag("business.operation", "fetch_and_register");

			// 実際のアプリではここでDBアクセスや外部API呼び出しが入ります。
			// 今回はダミーの待機時間を入れます。
			await Task.Delay(100);

			activity.AddEvent(new ActivityEvent("Business logic completed successfully."));
		}

		return View();
	}

	public async Task<IActionResult> Polling()
	{
		using var activity = AppDiagnostics.BackgroundTasks.StartActivity("SystemHealthPolling");

		// --- 1. 実際のポーリング処理（DBアクセスなど）をここで実行 ---
		// ※ここでは擬似的に、ランダムで「変更あり/なし」が変わるようにしています
		int updatedRecordCount = new Random().Next(0, 3);
		bool hasChanges = updatedRecordCount > 0;

		await Task.Delay(50); // DB確認などの待機時間

		// --- 2. 結果に応じた記録の制御 ---
		if (!hasChanges)
		{
			// 【変更がなかった場合】
			// プロセッサに「このトレースと、ここまでに発生したDB通信ログを全部捨てて」と伝えるタグをセット
			activity?.SetTag("polling.no_change", "true");

			// ILoggerのログも一切出力せずに終了する
			return Content("Polling executed. No changes.");
		}

		// 【変更があった場合】
		// トレースに情報を追加（タグがついていないので、AzureMonitorへ送信されます）
		activity?.SetTag("polling.result", "changes_detected");
		activity?.SetTag("polling.updated_count", updatedRecordCount);

		// ILogger での高速ログ出力も「変更があった時だけ」呼び出す
		LogPollingChangesDetected(updatedRecordCount);

		return Content($"Polling executed. {updatedRecordCount} changes recorded!");
	}
}
