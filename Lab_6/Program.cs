var builder = WebApplication.CreateBuilder(args);

// Load configuration files and secrets
builder.Configuration
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json",
                  optional: true)
    .AddEnvironmentVariables();

// Load user secrets only in development
if (builder.Environment.IsDevelopment())
{
    builder.Configuration.AddUserSecrets<Program>();
}

var app = builder.Build();

// Check environment
app.MapGet("/env", (IWebHostEnvironment env) => env.EnvironmentName);

// Read and return config values
app.MapGet("/", (IConfiguration config, IWebHostEnvironment env) =>
{
    return new
    {
        Environment = env.EnvironmentName,
        Title = config["AppSettings:Title"],
        //You're right to notice this — User Secrets work ONLY for Development, not for Production or Testing.
        //This is by design in ASP.NET Core.
        Secret = config["ApiKeys:OpenAI"] != null ? "Loaded" : "Missing"
    };
});

app.Run();

//✅ 1.USER SECRETS WORK ONLY IN DEVELOPMENT

//ASP.NET Core intentionally restricts User Secrets:

//✔ Development → allowed
//❌ Production → not allowed
//❌ Testing → not allowed

//So you should not store secrets for Production/Testing in User Secrets.