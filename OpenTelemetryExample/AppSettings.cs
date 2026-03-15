namespace OpenTelemetryExample;

public class AppSettings
{
	/// <summary>
	/// ログ出力のオンオフ。Azure Monitor に送信する前に、ログをフィルタリングするために使用します。
	/// AzureMonitor.ConnectionStringが空の状態で、trueになっているとエラーが起きるので注意が必要です。
	/// </summary>
	public bool LogOutput { get; set; } = false;
}
