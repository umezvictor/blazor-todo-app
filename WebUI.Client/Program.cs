using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Shared;
using WebUI.Client;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.Services.AddScoped<HttpClient>(sp =>
    new HttpClient
    {
        BaseAddress = new Uri(builder.HostEnvironment.BaseAddress)
    });

builder.Services.AddScoped<IRepository, HttpRepository>();
builder.Services.AddScoped<TodoState>();//add this to the program.cs of the main web app

await builder.Build().RunAsync();
