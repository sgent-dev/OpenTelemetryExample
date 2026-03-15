using System.Diagnostics;

namespace OpenTelemetryExample.Traces;

public class AppDiagnostics
{
	// アプリケーションのビジネスロジック全体を表すプレフィックス
	public const string Prefix = "OpenTelemetryExample.UseCase";

	// ユーザー登録などの業務フローごとのソース
	public static readonly ActivitySource UserRegistration = new($"{Prefix}.{nameof(UserRegistration)}");

	// バックグラウンド処理などその他のロジック用
	public static readonly ActivitySource BackgroundTasks = new($"{Prefix}.{nameof(BackgroundTasks)}");
}
