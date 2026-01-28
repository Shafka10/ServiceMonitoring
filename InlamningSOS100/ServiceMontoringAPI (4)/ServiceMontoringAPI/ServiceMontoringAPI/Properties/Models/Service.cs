using System.ComponentModel.DataAnnotations;

namespace ServiceMonitoringAPI.Models
{
    public class Service
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Url { get; set; }

        public bool Status { get; set; }
    }
}
