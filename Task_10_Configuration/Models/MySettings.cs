namespace Task_10_Configuration.Models
{
    // POCO class for strongly typed configuration binding
    public class MySettings
    {
        public string ApplicationName { get; set; } = string.Empty;
        public string Version { get; set; } = string.Empty;
        public int MaxItems { get; set; }
    }
}
