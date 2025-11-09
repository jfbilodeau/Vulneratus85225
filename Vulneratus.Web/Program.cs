var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

var connectionString = "DefaultEndpointsProtocol=https;AccountName=jfwasstorage;AccountKey=Dp8HNBM6Ra5nqvcQ7MyQNWRyzJIPfcNinWVcjkglTHQJL0Z7IM6p5vhjIb4AYziC5+d8LWWuik/3EurSuEhGUQ==;EndpointSuffix=core.windows.net";

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
