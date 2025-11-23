using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor.Services;
using CRM.Frontend;
using CRM.Frontend.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Configure HTTP Client for API
builder.Services.AddScoped(sp => new HttpClient 
{ 
    BaseAddress = new Uri("http://localhost:5170") // Backend API URL
});

// Add MudBlazor services
builder.Services.AddMudServices();

// Register frontend services
builder.Services.AddScoped<CustomerService>();

await builder.Build().RunAsync();
