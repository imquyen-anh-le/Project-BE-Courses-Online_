namespace Online_Courses_of_Qal.Model.Mutiple_Query
{
    public class Course_User_registered
    {
        public int? id_user { get; set; }
        public string name_user { get; set; }
        public string tk { get; set; }
        public string mk { get; set; }
        public string role { get; set; } = "user";
        public double balance { get; set; }
        public DateTime? create_at { get; set; }
        public List<Detail_Course> detail_Courses { get; set; }
    }
}
