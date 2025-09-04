using Npgsql;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Endpoint principale
app.MapGet("/", () => "Hello from my first Docker container! 🐳 Now with a database connection v2.0.");

// Nuovo endpoint per controllare la salute del DB
//app.MapGet("/db-check", async () => {
 //   try
 //   {
  //      // Legge la stringa di connessione dalla variabile d'ambiente che abbiamo messo nel docker-compose.yml
  //      var connectionString = builder.Configuration["DB_CONNECTION_STRING"];
//
 //       await using var dataSource = NpgsqlDataSource.Create(connectionString);
  //      await using var command = dataSource.CreateCommand("SELECT 1"); // Semplice query per testare la connessione
   //     await command.ExecuteScalarAsync();
//
//        return Results.Ok("Database connection is successful! v1.0");
 //   }
  //  catch (Exception ex)
   // {
    //    return Results.Problem($"Database connection failed: {ex.Message} ❌");
  //  }
//});
// Nuovo endpoint per controllare la salute del DB
app.MapGet("/db-check", async (IConfiguration config) => {
    try
    {
        // Legge il template della stringa dal ConfigMap
        var connectionTemplate = config["DB_CONNECTION_TEMPLATE"];
        // Legge la password dal Secret
        var password = config["DB_PASSWORD"];

        if (string.IsNullOrEmpty(connectionTemplate) || string.IsNullOrEmpty(password))
        {
            return Results.Problem("Configuration is missing (template or password).");
        }
        
        // Assembla la stringa di connessione finale
        var connectionString = connectionTemplate.Replace("{password}", password);
        
        await using var dataSource = NpgsqlDataSource.Create(connectionString);
        await using var command = dataSource.CreateCommand("SELECT 1");
        await command.ExecuteScalarAsync();

        return Results.Ok("Database connection is successful! v2.0 (Secure)");
    }
    catch (Exception ex)
    {
        return Results.Problem($"Database connection failed: {ex.Message} ❌");
    }
});

app.Run();