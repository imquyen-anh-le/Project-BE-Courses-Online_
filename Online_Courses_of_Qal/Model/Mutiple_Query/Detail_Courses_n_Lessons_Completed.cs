namespace Online_Courses_of_Qal.Model.Mutiple_Query
{
    public class Detail_Courses_n_Lessons_Completed
    {
        public int? id_cources { get; set; }
        public int id_user {  get; set; } 
        public string title { get; set; }
        public string? describe { get; set; } = "";
        public double price { get; set; }
        public string? avt_cource { get; set; }
        public int? registrations { get; set; } = 0;
        public DateTime? create_at { get; set; }
        public List<Lessons_extra_of_User> lessons_Extra_Of_Users { get; set; }
    }
}
