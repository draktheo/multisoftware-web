namespace MultiSoftwareWeb.Models
{
    public class MediaFile
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Url { get; set; } = string.Empty;

        public string Type { get; set; } = string.Empty;

        public DateTime UploadedAt { get; set; }
    }
}
