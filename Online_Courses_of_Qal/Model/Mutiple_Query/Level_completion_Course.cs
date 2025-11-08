namespace Online_Courses_of_Qal.Model.Mutiple_Query
{
    public class Level_completion_Course
    {
        public int? id_cources { get; set; }
        public string title { get; set; }
        public string? describe { get; set; } = "";
        public double price { get; set; }
        public string? avt_cource { get; set; }
        public int? registrations { get; set; } = 0;
        public DateTime? create_at { get; set; }
        public float percent_level_completion {  get; set; } // biểu thị phần trăm hoàn thành
        public List<lessons> list_lesson_completed { get; set; }
        public List<lessons> list_lesson_imcompleted { get; set; }

    }
}
