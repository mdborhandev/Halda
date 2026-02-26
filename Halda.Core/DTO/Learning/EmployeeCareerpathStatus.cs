using System.Text.Json;


namespace Halda.Core.DTO.Learning
{

    public class EmployeeCareerPathStatus
    {
        public List<ModuleStatus> Modules { get; set; } = new();
        public int TotalEstimatedTime { get; set; }
    }

    public class ModuleStatus
    {
        public string Id { get; set; } = string.Empty;
        public bool IsCompleted { get; set; }
    }
    public static class CareerPathStatusHelper
    {

        public static string FormatStatusString(EmployeeCareerPathStatus status)
        {
            return JsonSerializer.Serialize(status);
        }

        public static EmployeeCareerPathStatus ExtractStatusFromString(string statusString)
        {
            if (string.IsNullOrEmpty(statusString))
                throw new ArgumentException("Status string is null or empty.");

            try
            {
                return JsonSerializer.Deserialize<EmployeeCareerPathStatus>(statusString) ?? new EmployeeCareerPathStatus();
            }
            catch (JsonException ex)
            {
                throw new InvalidOperationException("Failed to parse the status string.", ex);
            }
        }

    }
}
