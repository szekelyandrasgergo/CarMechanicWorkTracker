using AutoSzerelo.Client;
using AutoSzerelo.Client.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("http://localhost:8001") });
builder.Services.AddScoped<CustomerService>();
builder.Services.AddScoped<JobService>();

await builder.Build().RunAsync();