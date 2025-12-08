using CorrelationId.DependencyInjection;
using CorrelationId.HttpClient;
using FileManagerAI.Services;
using LapsAI.Services;
using LapsAI.Shared.Services;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using OpenAI;
using SmartComponents.LocalEmbeddings;
using Syncfusion.Blazor;
using Syncfusion.Blazor.AI;
using Syncfusion.Blazor.SmartComponents;
using SyncfusionAISamples.Service;

namespace LapsAI
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                });

            // Syncfusion license
            Syncfusion.Licensing.SyncfusionLicenseProvider
                .RegisterLicense("Ngo9BigBOggjHTQxAR8/V1JFaF1cXGFCf1FpR2RGfV5ycUVHal9QTnRfUiweQnxTdEBiWHxecXVUT2FeWEZ0WkleYg==");

            // Syncfusion MAUI Blazor support
            builder.Services.AddSyncfusionBlazor();

            // SmartComponents + AI config (REQUIRED for Windows)
            string apiKey = "Api Key";
            string deploymentName = "model-name";

            OpenAIClient openAIClient = new OpenAIClient(apiKey);
            IChatClient openAiChatClient = openAIClient.GetChatClient(deploymentName).AsIChatClient();
            builder.Services.AddChatClient(openAiChatClient);
            builder.Services.AddSyncfusionSmartComponents().InjectOpenAIInference();

            // Other services
            builder.Services.AddScoped<FileManagerService>();
            builder.Services.AddMemoryCache();
            builder.Services.AddSingleton<LocalEmbedder>();
            builder.Services.AddSingleton<SyncfusionAIService>();
            builder.Services.AddSingleton<AzureAIService>();
            builder.Services.AddSingleton<IFormFactor, FormFactor>();
            builder.Services.AddCorrelationId();
            builder.Services.AddScoped<StorageService>();
            builder.Services.AddTransient<TokenHandler>();

            // HttpClient (OK)
            builder.Services.AddHttpClient<IAPIGateway, APIGateway>(http =>
            {
                http.BaseAddress = new Uri(AppSettings.APIGatewayBaseUrl);
            })
            .AddCorrelationIdForwarding()
            .AddHttpMessageHandler<TokenHandler>();

            // Blazor WebView
            builder.Services.AddMauiBlazorWebView();

#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
