namespace Online_Courses_of_Qal.Model
{
    public class course_activated
    {
        public int? id_cou_ac { get; set; }
        public int id_user { get; set; }
        public int id_course { get; set;}
        public DateTime? active_at { get; set; }
    }
}
