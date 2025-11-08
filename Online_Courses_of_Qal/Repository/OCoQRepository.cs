using Dapper;
using Npgsql;
using Online_Courses_of_Qal.Model;
using Online_Courses_of_Qal.Model.Mutiple_Query;
using Online_Courses_of_Qal.Model.Statistics;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Metrics;

namespace Online_Courses_of_Qal.Repository
{
    public class OCoQRepository : IOCoQRepository
    {
        private readonly IConfiguration _configuration;
        public OCoQRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        private IDbConnection Getconnection()
        {
            return new NpgsqlConnection(_configuration.GetConnectionString("MyConnection"));
        }
        // them xoa sua khoa hoc , bai hoc , user 
        // làm chức năng để người dùng xem khóa học => xem xong thì hoàn thành luôn và check luôn khóa học
        // đã hoàn thành hay chưa 
        #region thao tac va get user
        public async Task<List<users>> GetAll_User()
        {
            using var connection = Getconnection();
            var query = @"Select * from users";
            var list_user = await connection.QueryAsync<users>(query);
            return list_user.ToList();
        }
        public async Task<users> GetUser_byID(int id_user)
        {
            using var connection = Getconnection();
            var query = @"Select * from users where id_user = @id_user";
            var user = await connection.QuerySingleOrDefaultAsync<users>(query, new { id_user = id_user });
            return user;
        } 
        public async Task AddNewUser(users user)
        {
            using var connection = Getconnection();
            var query = @"insert into users(name_user,tk,mk,role,balance) 
            values(@name_user,@tk,@mk,@role::role_type,@balance) returning id_user;";
            var newid_user = await connection.QuerySingleAsync<int>(query, user);
            user.id_user = newid_user;
        }
        public async Task<int> Update_User(int id_user,string name_user,string mk)
        {
            using var connection = Getconnection();
            var query = @"update users 
                set name_user = @name_user,mk = @mk 
                where id_user = @id_user";
            var affected_row = await connection.ExecuteAsync(query, new { name_user = name_user , mk  = mk});
            return affected_row;
        }
        public async Task<int> Delete_User(int id_user)
        {
            using var connection = Getconnection();
            var query = @"delete from users where id_user = @id_user";
            var affected_row = await connection.ExecuteAsync(query, new { id_user = id_user });
            return affected_row;
        }
        #endregion

        // Courses __________________________________________
        public async Task<List<courses>> GetAllCourse()
        {
            using var connection = Getconnection();
            var query = @"select * from courses";
            var list_courses = await connection.QueryAsync<courses>(query);
            return list_courses.ToList();
        }
        public async Task<courses> GetCourse_by_ID(int id_cources)
        {
            using var connection = Getconnection();
            var query = @"select * from courses where id_cources = @id_cources";
            var course = await connection.QuerySingleOrDefaultAsync<courses>(query,new { id_cources = id_cources });
            return course;
        }
        public async Task AddNewCourse(courses course)
        {
            using var connection = Getconnection();
            var query = @"insert into courses(title,describe,price,avt_cource,registrations)
                values(@title,@describe,@price,@avt_cource,@registrations) returning id_cources
            ";
            var new_id_course = await connection.QuerySingleAsync<int>(query,course);
            course.id_cources = new_id_course;
        }
        public async Task<int> Update_Course(int id_cources, courses course)
        {
            using var connection = Getconnection();
            var query = @"update courses 
                set title = @title,
                describe = @describe,
                price = @price,
                avt_cource = @avt_cource
                where id_cources = @id_cources
            ";
            var affected_row = await connection.ExecuteAsync(query, course);
            return affected_row;
        }
        public async Task<int> Delete_Course(int id_cources)
        {
            using var connection = Getconnection();
            var query = @"delete from course 
                where id_cources = @id_cources
            ";
            var affected_row = await connection.ExecuteAsync(query,new { id_cources = id_cources });
            return affected_row;
        }

        // -- Lesson __________________________________________

        public async Task<List<lessons>> GetAll_Lesson()
        {
            using var connection = Getconnection();
            var query = @"select * from lessons";
            var list_lessons = await connection.QueryAsync<lessons>(query);
            return list_lessons.ToList();
        }
        public async Task<lessons> GetLessons_by_ID(int id_les)
        {
            using var connection = Getconnection();
            var query = @"select * from lessons where id_les = @id_les";
            var lesson = await connection.QuerySingleOrDefaultAsync<lessons>(query, new { id_les = id_les });
            return lesson;
        }
        public async Task AddNewLesson(lessons lesson)
        {
            using var connection = Getconnection();
            var query = @"insert into lessons(id_cources,title,document_attached,video,thoiluong)
                values(@id_cources,@title,@document_attached,@video,@thoiluong) returning id_les;
            ";
            var new_id_lesson = await connection.QuerySingleAsync<int>(query, lesson);
            lesson.id_les = new_id_lesson;
        }
        public async Task<int> Update_Lesson(int id_les, lessons lesson)
        {
            using var connection = Getconnection();
            var query = @"update lessons 
                set id_cources = @id_cources,
                title = @title,
                document_attached = @document_attached,
                video = @video
                thoiluong = @thoiluong
            ";
            var affected_row = await connection.ExecuteAsync(query, lesson);
            return affected_row;
        }
        public async Task<int> Delete_Lesson(int id_les)
        {
            using var connection = Getconnection();
            var query = @"delete from lessons 
                where id_les = @id_les
            ";
            var affected_row = await connection.ExecuteAsync(query, new { id_les = id_les });
            return affected_row;
        }

        // Lesson_Completion__________________________________________

        public async Task Add_Lesson_Completion(Completed_lesson comles)
        {
            using var connection = Getconnection();
            var query = @"insert into Completed_lesson(id_les,id_cources,id_user)
                        values(@id_les,@id_cources,@id_user)
            ";

            var new_id_com_les = await connection.QuerySingleAsync<int>(query, comles);
            comles.id_com_les = new_id_com_les;
        }
        public async Task<int> Delete_Lesson_Completion(int id_com_les)
        {
            using var connection = Getconnection();
            var query = @"delete from Completed_lesson where id_com_les = @id_com_les";
            var affected_row = await connection.ExecuteAsync(query, new { id_com_les = id_com_les });
            return affected_row;
        }
        public async Task<int> Update_Lesson_Completion(int id_com_les,Completed_lesson comles)
        {
            using var connection = Getconnection();
            var query = @"Update Lesson_Completion set 
                        id_les = @id_les, id_cources = @id_cources, id_user = @id_user
                        where id_com_les = @id_com_les;
            ";
            var affected_row = await connection.ExecuteAsync(query, comles);
            return affected_row;
        }
        // Course_Completion__________________________________________
        public async Task Add_Course_Completion(Completed_course comcou)
        {
            using var connection = Getconnection();
            var query = @"insert into Completed_course(id_cources,id_user)
                        values(@id_cources,@id_user) returning id_com_cou;
            ";

            var new_id_com_cou = await connection.QuerySingleAsync<int>(query, comcou);
            comcou.id_com_cou = new_id_com_cou;
        }
        public async Task<int> Update_Course_Completion(int id_com_cou,int id_cources,int id_user)
        {
            using var connection = Getconnection();
            var query = @"update completed_course set id_cources = @id_cources, id_user = @id_user where id_com_cou = @id_com_cou";
            var affected_row = await connection.ExecuteAsync(query, new { id_cources = id_cources, id_user = id_user, id_com_cou = id_com_cou });
            return affected_row;
        }
        public async Task<int> Delete_Course_Completion(int id_com_cou)
        {
            using var connection = Getconnection();
            var query = @"delete from completed_course where id_com_cou = @id_com_cou";
            var affected_row = await connection.ExecuteAsync(query, new { id_com_cou = id_com_cou });
            return affected_row;
        }

        // --- hàm nạp tiền mô phỏng

        // - tạo yêu cầu giao dịch 
        public async Task Make_a_Deposit_Transaction(transaction_ tran)
        {
            using var connection = Getconnection();
            var query = @"insert into transaction_(id_user,amount) values(@id_user,@amount) using id_tran;";
            var new_id_tran = await connection.QuerySingleAsync<int>(query, tran);
            tran.id_tran = new_id_tran;
        }
        // - xác nhận nạp tiền từ phía ng dùng ở tk ngân hàng 
        public async Task Comfirm_Deposit_Transaction(handle_bank handle_b)
        {
            using var connection = Getconnection();
            var query = @"insert into handle_bank(id_tran,action_) values(@id_tran,@action_) returning id_bank;";
            var new_id_bank = await connection.QuerySingleAsync<int>(query, handle_b);
            handle_b.id_bank = new_id_bank;
        }

        // hàm dùng để đki khóa học
        public async Task Buy_Courses(course_activated course_Activated)
        {
            using var connection = Getconnection();
            var query = @"insert into course_activated(id_user,id_cources) values(@id_user,@id_cources) returning id_cou_ac";
            var new_id_cou_ac = await connection.QuerySingleAsync<int>(query, course_Activated);
            course_Activated.id_course = new_id_cou_ac;
        }
        public async Task<int> Update_course_activated(int id_cou_ac,int id_user,int id_course)
        {
            using var connection = Getconnection();
            var query = @"update course_activated
                set id_user = @id_user,
                id_course = @id_course
                where id_cou_ac = @id_cou_ac
            ";
            var affected_row = await connection.ExecuteAsync(query,new { id_user  = id_user , id_course  = id_course , id_cou_ac = id_cou_ac });
            return affected_row;
        }

        public async Task<int> Delete_course_activated(int id_cou_ac)
        {
            using var connection = Getconnection();
            var query = @"delete from course_activated where id_cou_ac = @id_cou_ac";
            var affected_row = await connection.ExecuteAsync(query, new { id_cou_ac = id_cou_ac });
            return affected_row;
        }
        // get LOG ( thôg báo ) 
        public async Task<List<LOG_system_log>> Get_all_system_log()
        {
            using var connection = Getconnection();
            var query = @"Select * from sche_log.system_log";
            var list_system_log = await connection.QueryAsync<LOG_system_log>(query);
            return list_system_log.ToList();
        }
        public async Task<List<LOG_user_log>> Get_all_user_log()
        {
            using var connection = Getconnection();
            var query = @"Select * from sche_log.user_log";
            var list_user_log = await connection.QueryAsync<LOG_user_log>(query);
            return list_user_log.ToList();
        }
        public async Task<List<LOG_user_log>> Get_List_notify_ofUser(int id_user)
        {
            using var connection = Getconnection();
            var query = @"Select * from sche_log.user_log where id_user = @id_user";
            var list_user_log = await connection.QueryAsync<LOG_user_log>(query,new { id_user = id_user});
            return list_user_log.ToList();
        }

        // làm multiple 1 - 2 -3 cấp 

        // Cấp 1 
        public async Task<Detail_Course> Get_Detail_of_Course(int id_cources)
        {
            using var connection = Getconnection();
            var query = @"select c.id_cources,c.title,c.describe,c.price,c.avt_cource,c.registrations,c.create_at,
                l.id_les as id_les,l.title ,l.document_attached ,l.video ,l.thoiluong from courses as c join lessons as l 
                on l.id_cources = c.id_cources where c.id_cources = @id_cources    
            ;";
            Dictionary<int, Detail_Course> detail_c = new Dictionary<int, Detail_Course>();
            await connection.QueryAsync<Detail_Course, lessons, Detail_Course>(
                query,
                (course, lesson) =>
                {
                    if(!detail_c.TryGetValue(course.id_cources.Value,out var detail_Course)){
                        detail_Course = course;
                        detail_Course.lessons = new List<lessons>();
                        detail_c.Add(course.id_cources.Value, detail_Course);
                    }
                    if(lesson != null && lesson.id_les > 0)
                    {
                        detail_Course.lessons.Add(lesson);
                    }
                    return detail_Course;
                },
                splitOn : "id_les",
                param : new { id_cources = id_cources }
                );
            var res = detail_c.Values.SingleOrDefault();
            return res;
        }
        // Cấp 1,5 
        public async Task<List<Detail_Course>> GetAll_Detail_of_Course()
        {
            using var connection = Getconnection();
            var query = @"
                select c.id_cources,c.title,c.describe,c.price,c.avt_cource,c.registrations,c.create_at,
                l.id_les as id_les,l.title ,l.document_attached ,l.video ,l.thoiluong from courses as c join lessons as l 
                on l.id_cources = c.id_cources
            ";
            Dictionary<int, Detail_Course> detail_ = new Dictionary<int, Detail_Course>();
            await connection.QueryAsync<Detail_Course, lessons, Detail_Course>(query,
                (course,lesson) =>
                {
                    if(!detail_.TryGetValue(course.id_cources.Value,out var detail_Course))
                    {
                        detail_Course = course;
                        detail_Course.lessons = new List<lessons>();
                        detail_.Add(course.id_cources.Value, detail_Course);
                    }
                    if(lesson != null && lesson.id_les > 0)
                    {
                        detail_Course.lessons.Add(lesson);
                    }
                    return detail_Course;
                }, splitOn : "id_les"
                );
            var res = detail_.Values.ToList();
            return res;
        }
        // Cấp 2 
        public async Task<List<Course_User_registered>> Get_Detail_Course_User_registered(int id_user)
        {
            using var connection = Getconnection();
            var query = @"
                select u.*, 
                c1.id_cources as id_cources,c1.title,c1.describe,c1.price,c1.avt_cource,c1.registrations,c1.create_at,
                l.id_les as id_les,l.title ,l.document_attached ,l.video ,l.thoiluong
                from users as u join course_activated as c 
                on c.id_user = u.id_user 
                join courses as c1 
                on c1.id_cources = c.id_cources
                join lessons as l 
                on l.id_cources = c1.id_cources
                where u.id_user = @id_user
            ";
            Dictionary<int, Course_User_registered> keyValues1 = new Dictionary<int, Course_User_registered>();
            Dictionary<int, Detail_Course> keyValues2 = new Dictionary<int, Detail_Course>();

            await connection.QueryAsync<Course_User_registered, Detail_Course, lessons, Course_User_registered>(query,
                (user,course,lesson) =>
                {
                    if(!keyValues1.TryGetValue(user.id_user.Value,out var course_User_))
                    {
                        course_User_ = user;
                        course_User_.detail_Courses = new List<Detail_Course>();
                        keyValues1.Add(user.id_user.Value, course_User_);
                    }
                    if(course != null && course.id_cources > 0)
                    {
                        if(!keyValues2.TryGetValue(course.id_cources.Value,out var detail_cour))
                        {
                            detail_cour = course;
                            detail_cour.lessons = new List<lessons>();
                            keyValues2.Add(course.id_cources.Value, detail_cour);
                            course_User_.detail_Courses.Add(detail_cour);
                        }
                        if(lesson != null && lesson.id_les > 0)
                        {
                            detail_cour.lessons.Add(lesson);
                        }
                    }
                    return user;
                },
                splitOn : "id_cources,id_les",
                param : new { id_user = id_user }
                );
            var list_res = keyValues1.Values.ToList();
            return list_res;
        }
        // 
        public async Task<Level_completion_Course> Get_Detail_Level_completion_ofCourse(int id_cources)
        {
            using var connection = Getconnection();
            var query1 = @"Select * from courses where id_cources = @id_cources";
            var query2 = @"select l.* from lessons as l join 
                        Completed_lesson as cl 
                        on l.id_les = cl.id_les
                        where l.id_cources = @id_cources";
            var query3 = @"select * from lessons as l
                        where not exists(select 1 from Completed_lesson as cl 
                        where l.id_les = cl.id_les) and id_cources = @id_cources";
            var query4 = @"select Level_Completed_Course(@id_cources);";
            var qal = new
            {
                id_cources = id_cources
            };
            var res_query1 = await connection.QuerySingleOrDefaultAsync<Level_completion_Course>(query1, qal);
            var res_query2 = await connection.QueryAsync <lessons>(query2, qal);
            var res_query3 = await connection.QueryAsync<lessons>(query3, qal);
            var progress = await connection.QueryFirstOrDefaultAsync<float>(query4, qal);

            res_query1.percent_level_completion = progress;
            res_query1.list_lesson_completed = res_query2.ToList();
            res_query1.list_lesson_imcompleted = res_query3.ToList();

            return res_query1;
        }
        public async Task<List<courses>> Get_Courses_Completed()
        {
            using var connection = Getconnection();
            var query = @"	
            select c.* from courses as c join 
            Completed_course as cc
            on c.id_cources = cc.id_cources";
            var list_c_c = await connection.QueryAsync<courses>(query);
            return list_c_c.ToList();
        }
        
        public async Task<List<Detail_Courses_n_Lessons_Completed>> Detail_Coursecompleted_n_AllLesson_ofUser(int id_user)
        {
            using var con = Getconnection();
            var query = @"select c.*,l.id_les as id_les,l.id_cources,l.title,l.document_attached,l.video,l.thoiluong, 
                        case
	                        when exists(select 1 from Completed_lesson as cl where cl.id_les = l.id_les) then true
	                        else false
                        end as is_completed
                        from courses as c
                        join lessons as l
                        on c.id_cources = l.id_cources
                        where exists(select 1 from course_activated as ca 
                        where c.id_cources = ca.id_cources and id_user = @id_user)";
            Dictionary<int, Detail_Courses_n_Lessons_Completed> dic1 = new Dictionary<int, Detail_Courses_n_Lessons_Completed>();
            var list_detail_courses_completed = await con.QueryAsync<Detail_Courses_n_Lessons_Completed, Lessons_extra_of_User, Detail_Courses_n_Lessons_Completed>(
                query,
                (dtlc,leou) =>
                {
                    if(!dic1.TryGetValue(dtlc.id_cources.Value,out var d_t_l_c))
                    {
                        d_t_l_c = dtlc;
                        d_t_l_c.lessons_Extra_Of_Users = new List<Lessons_extra_of_User>();
                        dic1.Add(dtlc.id_cources.Value, d_t_l_c);
                    }
                    if(leou != null && leou.id_les > 0)
                    {
                        d_t_l_c.lessons_Extra_Of_Users.Add(leou);
                    }
                    return d_t_l_c;
                },
                splitOn : "id_les",
                param : new
                {
                    id_user = id_user
                });

            var list_res = dic1.Values.ToList();
            return list_res;
        }

        public async Task<users> Get_user_completed_lessons_rank1()
        {
            using var connection = Getconnection();

            var query = @"
            select b2.* from users as b2 join(
            select id_user, count(*) as dem from Completed_lesson 
            group by id_user) as b1
            on b1.id_user = b2.id_user
            order by b1.dem DESC
            limit 1";

            var usersList = await connection.QueryAsync<users>(query);
            return usersList.FirstOrDefault();
        }
        public async Task<users> Get_user_deposit_rank1()
        {
            using var connection = Getconnection();
            var query = @"select b1.* from users as b1 join 
            (select id_user,sum(amount) as sum_deposit_money from transaction_ 
			where status_tran = 'success'
            group by id_user) as b2 
            on b1.id_user = b2.id_user
            order by sum_deposit_money DESC 
            limit 1;";
            var user = await connection.QueryFirstOrDefaultAsync<users>(query);
            return user;
        }
        public async Task<courses> Get_courses_registered_rank1()
        {
            using var connection = Getconnection();
            var query = @"select * from courses
            where registrations = (select Max(registrations) from courses)";
            var course = await connection.QueryFirstOrDefaultAsync<courses>(query);
            return course;
        }
        // Lấy top 5 khóa học hot theo thời gian 
        public async Task<List<courses>> Get_Top_5_Hot_course_by_Week()
        {
            using var connection = Getconnection();
            var query = @"select * from get_top5_course_byWeek()";
            var list_course = await connection.QueryAsync<courses>(query);
            return list_course.ToList();
        }
        public async Task<List<courses>> Get_Top_5_Hot_course_by_Month()
        {
            using var connection = Getconnection();
            var query = @"select * from get_top5_course_byMonth()";
            var list_course = await connection.QueryAsync<courses>(query);
            return list_course.ToList();
        }
        public async Task<List<courses>> Get_Top_5_Hot_course_by_Year()
        {
            using var connection = Getconnection();
            var query = @"select * from get_top5_course_byYear()";
            var list_course = await connection.QueryAsync<courses>(query);
            return list_course.ToList();
        }
        // thống kê doanh thu theo tgian 
        public async Task<revenues> revenue_statistics_by_day(DateTime? dt)
        {
            using var connection = Getconnection();
            var targetDate = dt ?? DateTime.Now;
            var query = @"SELECT * FROM revenue_statistics_byday(@dt)";
            var sta = await connection.QueryFirstOrDefaultAsync<revenues>(query, new { dt = targetDate });
            return sta;
        }
        public async Task<revenues> revenue_statistics_by_month(int mm,int yyyy)
        {
            using var connection = Getconnection();
            var query = @"Select * from Revenue_statistics_bymonth(@mm,@yyyy)";
            var sta = await connection.QueryFirstOrDefaultAsync<revenues>(query, new { mm = mm,yyyy = yyyy});
            return sta;
        }
        public async Task<revenues> revenue_statistics_by_week(int w, int mm, int yyyy)
        {
            using var connection = Getconnection();
            var query = @"Select * from Revenue_statistics_byweek(@w,@mm,@yyyy)";
            var sta = await connection.QueryFirstOrDefaultAsync<revenues>(query, new { w = w, mm = mm, yyyy = yyyy });
            return sta;
        }
        public async Task<revenues> revenue_statistics_by_year(int yyyy)
        {
            using var connection = Getconnection();
            var query = @"Select * from Revenue_statistics_byyear(@yyyy)";
            var sta = await connection.QueryFirstOrDefaultAsync<revenues>(query, new { yyyy = yyyy });
            return sta;
        }
        // thống kê số giờ học 
        public async Task<Average_study> Average_study_week_statistics(int w, int mm, int yyyy)
        {
            using var connection = Getconnection();
            var query = @"select * from Average_study_week_statistics(@w,@mm,@yyyy);";
            var as_s = await connection.QueryFirstOrDefaultAsync<Average_study>(query, new { w = w,mm = mm, yyyy = yyyy });
            return as_s;
        }
        public async Task<Average_study> Average_study_month_statistics(int mm, int yyyy)
        {
            using var connection = Getconnection();
            var query = @"select * from Average_study_month_statistics(@mm,@yyyy);";
            var as_s = await connection.QueryFirstOrDefaultAsync<Average_study>(query, new { mm = mm, yyyy = yyyy });
            return as_s;
        }
        public async Task<Average_study> Average_study_year_statistics(int yyyy)
        {
            using var connection = Getconnection();
            var query = @"select * from Average_study_year_statistics(@yyyy);";
            var as_s = await connection.QueryFirstOrDefaultAsync<Average_study>(query, new { yyyy = yyyy });
            return as_s;
        }
        // Lấy ra top 5 người dùng có tgain học trung bình cao nhất theo tgian
        public async Task<Average_study> Get_top5_Average_study_week_statistics(int w, int mm, int yyyy)
        {
            using var connection = Getconnection();
            var query = @"select * from Average_study_week_statistics(@w,@mm,@yyyy) 
                        order by thoiluongavg DESC
                        limit 5;";
            var as_s = await connection.QueryFirstOrDefaultAsync<Average_study>(query, new { w = w, mm = mm, yyyy = yyyy });
            return as_s;
        }

        // Nhóm hàng thống kê giao dịch trog hệ thống 
        public async Task<List<statistics_trans>> statistics_month_trans(int mm,int yyyy)
        {
            using var connection = Getconnection();
            var query = @"select * from statistics_month_trans(@mm,@yyyy)";
            var res = await connection.QueryAsync<statistics_trans>(query, new {mm = mm, yyyy = yyyy});
            return res.ToList();
        }
        public async Task<List<statistics_trans>> statistics_year_trans(int yyyy)
        {
            using var connection = Getconnection();
            var query = @"select * from statistics_year_trans(@yyyy)";
            var res = await connection.QueryAsync<statistics_trans>(query, new { yyyy = yyyy });
            return res.ToList();
        }
        //[4] nhóm hàm so sánh doanh thu giữa các khóa học 
        public async Task<List<revenue_Courses>> Compare_revenue_month_courses(int mm, int yyyy)
        {
            using var connection = Getconnection();
            var query = "select * from Compare_revenue_month_courses(@mm,@yyyy);";
            var res = await connection.QueryAsync<revenue_Courses>(query, new { mm = mm,yyyy = yyyy });
            return res.ToList();
        }
        public async Task<List<revenue_Courses>> Compare_revenue_year_courses(int yyyy)
        {
            using var connection = Getconnection();
            var query = "select * from Compare_revenue_year_courses(@yyyy);";
            var res = await connection.QueryAsync<revenue_Courses>(query, new {yyyy = yyyy });
            return res.ToList();
        }

        // Đăng ký đăng nhâp

        public async Task<users> LogIn(string tk)
        {
            using var connection = Getconnection();
            var query = @"Select * from users where tk = @tk";
            var res = await connection.QueryFirstOrDefaultAsync<users>(query, new {tk = tk});
            return res;
        }
        public async Task<Boolean> SignUp(string name_user, string tk, string mk, string re_enter_mk)
        {
            using var connection = Getconnection();
            var query = @"select sign_up(@name_user,@tk,@mk,@re_enter_mk);";
            var is_success = await connection.QueryFirstAsync<bool>(query,
                new { name_user = name_user, tk = tk, mk = mk, re_enter_mk = re_enter_mk });
            return is_success;
        }
    }
}
