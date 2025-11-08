using Online_Courses_of_Qal.Model;
using Online_Courses_of_Qal.Model.Mutiple_Query;
using Online_Courses_of_Qal.Model.Statistics;

namespace Online_Courses_of_Qal.Repository
{
    public interface IOCoQRepository
    {
        Task<List<users>> GetAll_User();
        Task<users> GetUser_byID(int id_user);
        Task<int> Update_User(int id_user, string name_user, string mk);
        Task<int> Delete_User(int id_user);
        Task AddNewUser(users user);
        // 
        Task<List<courses>> GetAllCourse();
        Task<courses> GetCourse_by_ID(int id_cources);
        Task AddNewCourse(courses course);
        Task<int> Update_Course(int id_cources, courses course);
        Task<int> Delete_Course(int id_cources);
        // 
        Task<List<lessons>> GetAll_Lesson();
        Task<lessons> GetLessons_by_ID(int id_les);
        Task AddNewLesson(lessons lesson);
        Task<int> Update_Lesson(int id_les, lessons lesson);
        Task<int> Delete_Lesson(int id_les);
        //
        Task Add_Lesson_Completion(Completed_lesson comles);
        Task<int> Update_Course_Completion(int id_com_cou, int id_cources, int id_user);
        Task<int> Delete_Course_Completion(int id_com_cou);
        Task Add_Course_Completion(Completed_course comcou);
        Task<int> Delete_Lesson_Completion(int id_com_les);
        Task<int> Update_Lesson_Completion(int id_com_les, Completed_lesson comles);
        //
        Task<Detail_Course> Get_Detail_of_Course(int id_cources);
        Task<List<Detail_Course>> GetAll_Detail_of_Course();
        Task<List<Course_User_registered>> Get_Detail_Course_User_registered(int id_user);
        Task<Level_completion_Course> Get_Detail_Level_completion_ofCourse(int id_cources);
        Task<List<Detail_Courses_n_Lessons_Completed>> Detail_Coursecompleted_n_AllLesson_ofUser(int id_user);
        Task<users> Get_user_completed_lessons_rank1();
        Task<users> Get_user_deposit_rank1();
        Task<courses> Get_courses_registered_rank1();
        Task<List<courses>> Get_Top_5_Hot_course_by_Week();
        Task<List<courses>> Get_Top_5_Hot_course_by_Month();
        Task<List<courses>> Get_Top_5_Hot_course_by_Year();
        Task<revenues> revenue_statistics_by_day(DateTime? dt);
        Task<revenues> revenue_statistics_by_week(int w, int mm, int yyyy);
        Task<revenues> revenue_statistics_by_month(int mm, int yyyy);
        Task<revenues> revenue_statistics_by_year(int yyyy);
        Task<Average_study> Average_study_week_statistics(int w, int mm, int yyyy);
        Task<Average_study> Average_study_month_statistics(int mm, int yyyy);
        Task<Average_study> Average_study_year_statistics(int yyyy);
        Task<List<statistics_trans>> statistics_month_trans(int mm, int yyyy);
        Task<List<statistics_trans>> statistics_year_trans(int yyyy);
        Task<List<revenue_Courses>> Compare_revenue_month_courses(int mm, int yyyy);
        Task<List<revenue_Courses>> Compare_revenue_year_courses(int yyyy);
        //
        Task<users> LogIn(string tk);
        Task<Boolean> SignUp(string name_user, string tk, string mk, string re_enter_mk);
    }
}
