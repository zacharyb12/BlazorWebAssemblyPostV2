using Blazored.LocalStorage;
using BlazorWebAssemblyPost.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

namespace BlazorWebAssemblyPost
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebAssemblyHostBuilder.CreateDefault(args);
            builder.RootComponents.Add<App>("#app");
            builder.RootComponents.Add<HeadOutlet>("head::after");

            // 1. On ajoute le LocalStorage en premier
            builder.Services.AddBlazoredLocalStorage();

            // 2. On enregistre le JwtHandler
            builder.Services.AddScoped<JwtHandler>();

            // 3. On remplace ta configuration HttpClient par celle-ci :
            // Elle fait exactement la même chose mais AJOUTE le Handler
            builder.Services.AddHttpClient("MyAPI", client =>
            {
                client.BaseAddress = new Uri("http://localhost:5290");
            })
            .AddHttpMessageHandler<JwtHandler>();

            // Cette ligne permet à tes services d'injecter 'HttpClient' normalement
            builder.Services.AddScoped(sp => sp.GetRequiredService<IHttpClientFactory>().CreateClient("MyAPI"));

            // 4. Tes services (ils recevront le HttpClient configuré juste au-dessus)
            builder.Services.AddScoped<AuthService>();
            builder.Services.AddScoped<PostService>();
            builder.Services.AddScoped<UserService>();

            // 5. Système d'autorisation
            builder.Services.AddAuthorizationCore();

            await builder.Build().RunAsync();
        }
    }
}
