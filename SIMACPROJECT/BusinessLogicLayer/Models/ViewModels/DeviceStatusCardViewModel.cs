namespace BusinessLogicLayer.Models.ViewModels
{
    public class DeviceStatusCardViewModel
    {
        public string DeviceId { get; set; }
        public string Type { get; set; }
        public string Location { get; set; }
        public string Status { get; set; }
        public bool Critical { get; set; }
        public DateTime? LastSeen {  get; set; }
        public string LinkedSystem { get; set; }
        public Dictionary<string, string> Info { get; set; } = new Dictionary<string, string>();
    }
}
