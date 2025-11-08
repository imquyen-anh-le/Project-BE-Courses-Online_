namespace Online_Courses_of_Qal.Model
{
    public class LOG_system_log
    {
        public int? s_log_id {  get; set; }
        public string target_table { get; set; }
        public int target_id { get; set; }
        public string type_action_ { get; set; }
        public string? old_value { get; set; }
        public string? new_value { get; set; }
        public DateTime? log_created_at { get; set; }

    }
}
