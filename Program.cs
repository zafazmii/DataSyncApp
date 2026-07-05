using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

using var httpClient = new HttpClient { BaseAddress = new Uri("http://test-demo.aemenersol.com/") };
using var dbContext = new AppDbContext();

Console.WriteLine("Starting Data Synchronization Job...");

try
{
    // 1. AUTHENTICATION
    Console.WriteLine("Logging in to Web API...");
    var loginResponse = await httpClient.PostAsJsonAsync("api/Account/Login", new LoginRequest());
    loginResponse.EnsureSuccessStatusCode();
    
    string rawJsonResponse = await loginResponse.Content.ReadAsStringAsync();
    using var jsonDoc = JsonDocument.Parse(rawJsonResponse);
    var root = jsonDoc.RootElement;
    
    string token = root.ValueKind == JsonValueKind.String 
        ? (root.GetString() ?? "") 
        : throw new Exception("API did not return a raw token string.");

    // 2. FETCH THE DATA
    httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

    Console.WriteLine("Fetching platforms and wells dataset...");
    var dataResponse = await httpClient.GetAsync("api/PlatformWell/GetPlatformWellActual");
    dataResponse.EnsureSuccessStatusCode();

    var jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
    var apiPlatforms = await dataResponse.Content.ReadFromJsonAsync<List<ApiPlatformDto>>(jsonOptions) ?? new();

    Console.WriteLine($"Processing {apiPlatforms.Count} platforms from payload...");

    // 3. THE UPSERT ENGINE (Insert or Update)
    foreach (var apiPlatform in apiPlatforms)
    {
        var existingPlatform = await dbContext.Platforms
            .Include(p => p.Wells)
            .FirstOrDefaultAsync(p => p.Id == apiPlatform.Id);

        if (existingPlatform == null)
            existingPlatform = await dbContext.Platforms.IgnoreQueryFilters().Include(p => p.Wells).FirstOrDefaultAsync(p => p.Id == apiPlatform.Id);

        if (existingPlatform == null)
        {
            // Platform does not exist -> Full INSERT
            var newPlatform = new Platform
            {
                Id = apiPlatform.Id,
                Name = apiPlatform.UniqueName,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                Wells = apiPlatform.Wells.Select(w => new Well
                {
                    Id = w.Id,
                    Name = w.UniqueName,
                    Status = "Active", // Safe default since API does not provide a status field
                    Latitude = w.Latitude,
                    Longitude = w.Longitude,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                }).ToList()
            };
            dbContext.Platforms.Add(newPlatform);
            Console.WriteLine($"[INSERT] Created Platform: {newPlatform.Name} (ID: {newPlatform.Id})");
        }
        else
        {
            // Platform exists -> UPDATE fields
            existingPlatform.Name = apiPlatform.UniqueName;
            existingPlatform.UpdatedAt = DateTime.UtcNow;

            foreach (var apiWell in apiPlatform.Wells)
            {
                var existingWell = existingPlatform.Wells.FirstOrDefault(w => w.Id == apiWell.Id);

                if (existingWell == null)
                {
                    // Well does not exist -> INSERT well
                    existingPlatform.Wells.Add(new Well
                    {
                        Id = apiWell.Id,
                        Name = apiWell.UniqueName,
                        Status = "Active",
                        Latitude = apiWell.Latitude,
                        Longitude = apiWell.Longitude,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    });
                }
                else
                {
                    // Well exists -> UPDATE well fields
                    existingWell.Name = apiWell.UniqueName;
                    existingWell.UpdatedAt = DateTime.UtcNow;
                }
            }
            Console.WriteLine($"[UPDATE] Synchronized Platform: {existingPlatform.Name} (ID: {existingPlatform.Id})");
        }
    }

    // 4. COMMIT CHANGES TO DATABASE
    Console.WriteLine("Saving transactions to local database...");
    await dbContext.SaveChangesAsync();
    Console.WriteLine("Sync Complete!");
}
catch (Exception ex)
{
    Console.WriteLine($"Critical Sync Failure: {ex.Message}");
}