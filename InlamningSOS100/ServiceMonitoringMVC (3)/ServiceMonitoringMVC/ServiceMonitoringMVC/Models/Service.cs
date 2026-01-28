namespace ServiceMonitoringMVC.Models
{
    public class Service
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Url { get; set; }
        public bool Status { get; set; }
    }
}
