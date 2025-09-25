using fs_b_2025_api_20250925_1.Models;

namespace fs_b_2025_api_20250925_1.Models
{
     internal record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
    {
        public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
    }
}
