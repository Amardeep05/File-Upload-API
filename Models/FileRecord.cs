namespace File_Upload_API.Models
{
    public class FileRecord
    {
        public int Id { get; set; }
        public string ? FileName { get; set; }
        public string ? FilePath { get; set; }
        public string ? ContentType { get; set; }
        public DateTime ? UploadedOn { get; set; }

    }
}
