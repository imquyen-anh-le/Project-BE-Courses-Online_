namespace Online_Courses_of_Qal.Model
{
    public class transaction_
    {
        public int? id_tran { get; set; }
        public int id_user { get; set; }
        public double amount { get; set; }
        public string status_tran { get; set; }
        public DateTime? tran_at { get; set; }
    }
}
