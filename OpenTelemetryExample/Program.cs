using Azure.Monitor.OpenTelemetry.AspNetCore;
using OpenTelemetry.Trace;
using OpenTelemetryExample;
using OpenTelemetryExample.Traces;

var builder = WebApplication.CreateBuilder(args);

// appsettings.json から AppSettings クラスにマッピングして取得
var appSettings = builder.Configuration.GetSection(nameof(AppSettings)).Get<AppSettings>() ?? new AppSettings();

// Add services to the container.
builder.Services.AddControllersWithViews();

// --- OpenTelemetry 設定 ---
if (appSettings.LogOutput)
{
	// builder.Services.AddOpenTelemetry().UseAzureMonitor()
	// で自動的にappsettings.{環境名}.jsonに設定した "AzureMonitor:ConnectionString" を探しに行きます。
	builder.Services.AddOpenTelemetry()
	.UseAzureMonitor()
	.WithTracing(tracing =>
	{
		// MySqlConnector 内部の自動トレースをオンにする
		tracing.AddSource("MySqlConnector");
		tracing.AddSource($"{AppDiagnostics.Prefix}.*");
		// 継承用プロセッサを登録
		tracing.AddProcessor(new TagInheritanceProcessor());
		// ヘルスチェック除去（Trace用）
		tracing.AddProcessor(new HealthCheckFilterProcessor());
		// Blazorの内部通信除去プロセッサ
		// tracing.AddProcessor(new BlazorFilterProcessor());
		// ポーリングの動的ノイズ除去プロセッサ
		tracing.AddProcessor(new PollingNoiseFilterProcessor());
	});
}

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
	app.UseExceptionHandler("/Home/Error");
	// The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
	app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
	name: "default",
	pattern: "{controller=Home}/{action=Index}/{id?}")
	.WithStaticAssets();


app.Run();
