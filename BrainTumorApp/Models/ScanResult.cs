namespace BrainTumorApp.Models
{
    public class ScanResult
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string ImagePath { get; set; }
        public string Prediction { get; set; }
        public double Confidence { get; set; }
        public DateTime UploadDate { get; set; } = DateTime.Now;

        public User User { get; set; }
    }
}