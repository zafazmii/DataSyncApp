using System.Collections.Generic;
using System.Text.Json.Serialization;

public class LoginRequest
{
    public string Username { get; set; } = "user@aemenersol.com"; //Hardcoded for this test, but in a real application, this would be provided by the user.
    public string Password { get; set; } = "Test@123"; //Same as above, hardcoded for testing purposes.
}

public class LoginResponse
{
    public string Token { get; set; } = string.Empty;
}

public class ApiPlatformDto
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("uniqueName")]
    public string UniqueName { get; set; } = string.Empty;
    
    [JsonPropertyName("well")]
    public List<ApiWellDto> Wells { get; set; } = new();
}

public class ApiWellDto
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("uniqueName")]
    public string UniqueName { get; set; } = string.Empty;

    [JsonPropertyName("latitude")]

    public double Latitude { get; set; }

    [JsonPropertyName("longitude")]
    public double Longitude { get; set; }   
}