namespace Online_Courses_of_Qal.Model
{
    public class courses
    {
        public int? id_cources { get; set; }
        public string title { get; set; }
        public string? describe { get; set; } = "";
        public double price { get; set; }
        public string? avt_cource { get; set; }
        public int? registrations { get; set; } = 0;
        public DateTime? create_at {  get; set; } 
    }
}
