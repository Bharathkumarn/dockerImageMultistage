var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages();

var app = builder.Build();

// Maps your Pages folder automatically so / opens Index.cshtml 12345678
app.MapRazorPages();

app.Run();