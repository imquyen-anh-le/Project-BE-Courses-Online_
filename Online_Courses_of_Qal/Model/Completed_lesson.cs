namespace Online_Courses_of_Qal.Model
{
    public class Completed_lesson
    {
        public int? id_com_les {  get; set; }
        public int id_les { get; set; }
        public int id_cources { get; set; }
        public int id_user { get; set; }
        public DateTime? completed_at { get; set; }
    }
}
