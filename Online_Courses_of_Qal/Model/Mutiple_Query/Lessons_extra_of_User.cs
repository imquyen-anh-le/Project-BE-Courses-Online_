namespace Online_Courses_of_Qal.Model.Mutiple_Query
{
    public class Lessons_extra_of_User
    {
        public int? id_les { get; set; }
        public int id_cources { get; set; }
        public string title { get; set; }
        public string? document_attached { get; set; }
        public string? video { get; set; }
        public int thoiluong { get; set; }
        public Boolean is_completed { get; set; }
    }
}
