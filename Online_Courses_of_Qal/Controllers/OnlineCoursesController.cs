using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Online_Courses_of_Qal.Model;
using Online_Courses_of_Qal.Model.Mutiple_Query;
using Online_Courses_of_Qal.Model.Statistics;
using Online_Courses_of_Qal.Repository;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Online_Courses_of_Qal.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OnlineCoursesController : ControllerBase
    {
        private readonly IOCoQRepository _coqRepository;
        private readonly IWebHostEnvironment _env;
        public OnlineCoursesController(IOCoQRepository coqRepository, IWebHostEnvironment env)
        {
            _coqRepository = coqRepository;
            _env = env;
        }

        [HttpGet("Get_All_User")]
        public async Task<ActionResult<List<users>>> GetAll_User()
        {
            var res = await _coqRepository.GetAll_User();
            if (res.Count == 0)
            {
                return BadRequest("Danh Sách User Rỗng");
            }
            return Ok(res);
        }
        [HttpPut("Update_user")]
        public async Task<ActionResult> Update_User(int id_user, [FromBody] update_user_DTO uuD)
        {
            try
            {
                var user_updating = await _coqRepository.GetUser_byID(id_user);
                if (user_updating == null)
                {
                    return BadRequest("Không Tìm Thấy Người Dùng Này");
                }
                users usernow = new users();
                var mk = (uuD.mk == null || uuD.mk == "string") ? user_updating.mk : uuD.mk;
                var name_user = (uuD.name_user == null || uuD.name_user == "string") ? user_updating.name_user : uuD.name_user;

                var res = await _coqRepository.Update_User(id_user, name_user, mk);
                if (res == 0)
                {
                    return BadRequest("Update không thành công");
                }
                return Ok("Success");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Đã xảy ra lỗi {ex.Message} khi update người dùng");
            }
        }
        [HttpDelete("Delete_user")]
        public async Task<ActionResult> Delete_User(int id_user)
        {
            try
            {
                var res = await _coqRepository.Delete_User(id_user);
                if (res == 0)
                {
                    return BadRequest("Xóa Không Thành Công");
                }
                return Ok("Success");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Găp Lỗi {ex.Message} khi xóa người dùng");
            }
        }
        [HttpPost("AddnewUser")]
        public async Task<ActionResult> AddNewUser(users user)
        {
            try
            {
                await _coqRepository.AddNewUser(user);
                return Ok("Thêm Thành Công");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Găp Lỗi {ex.Message} khi thêm người dùng");
            }
        }
        // _______________________-________________-_____________
        [HttpPost("Add_New_Course")]
        public async Task<ActionResult> AddNewCourse([FromForm] courses course, IFormFile? fileavt_c)
        {
            try
            {
                //check các trường kp file
                if (course.title == null) return BadRequest("Vui Lòng Nhập Tên Khóa Học");
                if (course.price < 0 || course.price == null) return BadRequest("Vui lòng nhập giá khóa học lợp lệ và > 0");
                var list_typeimgvalid = new List<string>() { "image/jpeg", "image/png", "image/jpg" };
                var default_img = "8f9cf9c47498fc54329790d635b4db19.jpg";
                var filepath_storeDB = $"/uploads/default_img/{default_img}";
                if (fileavt_c != null && fileavt_c.Length > 0)
                {
                    if (list_typeimgvalid.Contains(fileavt_c.ContentType)) {
                        var unique_filename = Guid.NewGuid() + Path.GetExtension(fileavt_c.FileName);
                        var path_Uploadfold = Path.Combine(_env.WebRootPath, "uploads", "img_courses");
                        var filepathfinal = Path.Combine(path_Uploadfold, unique_filename);
                        using (var stream = new FileStream(filepathfinal, FileMode.Create))
                        {
                            await fileavt_c.CopyToAsync(stream);
                        }
                        filepath_storeDB = $"/uploads/img_courses/{unique_filename}";
                    }
                    else
                    {
                        return BadRequest("Vui Lòng Tải lên file ảnh hợp lệ");
                    }
                }
                var course_add = new courses()
                {
                    title = course.title,
                    price = course.price,
                    describe = course.describe,
                    avt_cource = filepath_storeDB
                };
                await _coqRepository.AddNewCourse(course_add);
                return Ok("Thêm Thành Công");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Phát sinh lỗi {ex.Message} khi thêm mới khóa học");
            }
        }
        public static string FormatThoiLuong(int minute)
        {
            var value_hour = (minute >= 60) ? minute / 60 : 0;
            var value_minute = (minute >= 60) ? minute % 60 : minute;

            if (value_hour > 0 && value_minute > 0)
            {
                return $"{value_hour} hours {value_minute} minutes";
            }
            else if (value_hour > 0)
            {
                return $"{value_hour} hours";
            }
            else
            {
                return $"{value_minute} minutes";
            }
        }

        [HttpPut("Update_in4_Courses")]
        public async Task<ActionResult> Update_Course(int id_cources, [FromForm] update_courses_DTO courseDTO, IFormFile? f_a_update)
        {
            try
            {
                var course_updated = await _coqRepository.GetCourse_by_ID(id_cources);
                if (course_updated == null)
                {
                    return NotFound("Không tìm thấy người dùng này");
                }
                var avt_cource_update = course_updated.avt_cource;
                var list_typeimgvalid = new List<string>() { ".jpeg", ".png", ".jpg" };
                if (f_a_update != null && f_a_update.Length > 0)
                {
                    if (list_typeimgvalid.Contains(Path.GetExtension(f_a_update.FileName).ToLower())) {
                        var unique_path = Guid.NewGuid() + Path.GetExtension(f_a_update.FileName);
                        var uploadfold_path = Path.Combine(_env.WebRootPath, "uploads", "img_courses");
                        var finalpath = Path.Combine(uploadfold_path, unique_path);

                        using (var stream = new FileStream(finalpath, FileMode.Create))
                        {
                            await f_a_update.CopyToAsync(stream);
                        }

                        avt_cource_update = $"/upload/img_courses/{unique_path}";
                    }
                    else
                    {
                        return BadRequest("File Không hợp lệ");
                    }
                }

                var courseUD = new courses()
                {
                    id_cources = id_cources,
                    title = (courseDTO.title == null) ? course_updated.title : courseDTO.title,
                    describe = (courseDTO.describe == null) ? course_updated.describe : courseDTO.describe,
                    price = (courseDTO.price == 0 || courseDTO.price == null) ? course_updated.price : courseDTO.price.Value,
                    avt_cource = avt_cource_update,
                    registrations = course_updated.registrations,
                    create_at = course_updated.create_at
                };

                var affected_row = await _coqRepository.Update_Course(id_cources, courseUD);
                if (affected_row == 0)
                {
                    return BadRequest("Update không thành công");
                }
                return Ok("Update thành công");
            }
            catch (Exception ex)
            {
                return StatusCode(400, $"Có lỗi {ex.Message} khi update khóa học");
            }
        }

        [HttpDelete("Delete_Course")]
        public async Task<ActionResult> Delete_Course(int id_cources)
        {
            var affected_row = await _coqRepository.Delete_Course(id_cources);
            if (affected_row == 0)
            {
                return BadRequest("Xóa không thành công");
            }
            return Ok("Xóa thành công");
        }
        // ______________________________________________________
        [HttpPost("Add_New_Lesson")]
        public async Task<ActionResult> AddNewLesson([FromForm] lessons les, IFormFile? video1, IFormFile? docx)
        {
            try
            {
                // video bài học bắt buộc phải có , docx thì không , làm luôn cả update video và docx khác 
                if (les.id_cources <= 0 || les.id_cources == null) return BadRequest("Vui Lòng Nhập Khóa Học của bài học này");
                if (les.title == null) return BadRequest("Thiếu Tiêu đề bài học");
                if (les.thoiluong == null || les.thoiluong <= 0) return BadRequest("Vui lòng nhập Thời Lượng Bài Học");

                var file_docx_extension = new List<string>() { ".pdf", ".docx", ".txt" };
                var file_video_extension = new List<string>() { ".mp3", ".mp4" };
                var filepathVideo_storeDB = "";
                var filepathDocx_storeDB = "";


                if (video1 == null || video1.Length == 0)
                {
                    return BadRequest("Vui lòng tải lên file bài giảng");
                }
                else
                {
                    if (file_video_extension.Contains(Path.GetExtension(video1.FileName).ToLower()))
                    {
                        var unique_path_video = Guid.NewGuid() + Path.GetExtension(video1.FileName);
                        var path_uploadfold = Path.Combine(_env.WebRootPath, "uploads", "video_lessons");
                        var finalPathvideo = Path.Combine(path_uploadfold, unique_path_video);

                        using (var stream = new FileStream(finalPathvideo, FileMode.Create))
                        {
                            await video1.CopyToAsync(stream);
                        }
                        filepathVideo_storeDB = $"uploads/video_lessons/{unique_path_video}";
                    }
                    else
                    {
                        return BadRequest("Vui lòng tải file video bài giảng lên");
                    }
                    if (file_docx_extension.Contains(Path.GetExtension(docx.FileName).ToLower()))
                    {
                        var unique_path_docx = Guid.NewGuid() + Path.GetExtension(docx.FileName);
                        var path_uploadfold = Path.Combine(_env.WebRootPath, "uploads", "file_attached");
                        var finalPathdocx = Path.Combine(path_uploadfold, unique_path_docx);

                        using (var stream = new FileStream(finalPathdocx, FileMode.Create))
                        {
                            await docx.CopyToAsync(stream);
                        }
                        filepathDocx_storeDB = $"uploads/file_attached/{unique_path_docx}";
                    }
                    else
                    {
                        filepathDocx_storeDB = "Hiện tại chưa có tài liệu bài giảng ...";
                    }

                }

                var les_current_add = new lessons()
                {
                    id_cources = les.id_cources,
                    title = les.title,
                    document_attached = filepathDocx_storeDB,
                    video = filepathVideo_storeDB,
                    thoiluong = les.thoiluong
                };

                await _coqRepository.AddNewLesson(les_current_add);
                return Ok("Thêm Thành Công");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Phát Sinh lỗi : {ex.Message} khi thêm bài học");
            }
        }

        [HttpPut("Update_Lessons")]
        public async Task<ActionResult> Update_Lesson(int id_les, [FromForm] update_lesson_DTO update_Lesson_DTO, IFormFile? video1, IFormFile? docx)
        {
            try
            {
                var lessons_updating = await _coqRepository.GetLessons_by_ID(id_les);
                if (lessons_updating == null)
                {
                    return NotFound("Không tìm thấy bài giảng ..");
                }
                var updating_video = lessons_updating.video;
                var updating_docx = lessons_updating.document_attached;
                var file_docx_extension = new List<string>() { ".pdf", ".docx", ".txt" };
                var file_video_extension = new List<string>() { ".mp3", ".mp4" };

                if (video1 != null && video1.Length > 0)
                {
                    if (file_video_extension.Contains(Path.GetExtension(video1.FileName).ToLower()))
                    {
                        var unique_video_path = Guid.NewGuid() + Path.GetExtension(video1.FileName).ToLower();
                        var uploads_path = Path.Combine(_env.WebRootPath, "uploads", "video_lessons");
                        var finalPath = Path.Combine(uploads_path, unique_video_path);

                        using (var stream = new FileStream(finalPath, FileMode.Create))
                        {
                            await video1.CopyToAsync(stream);
                        }

                        updating_video = $"/uploads/video_lessons/${unique_video_path}";
                    }
                    else
                    {
                        return BadRequest("Vui Lòng Tải lên file ảnh hợp lệ");
                    }
                }

                if (docx != null && docx.Length > 0)
                {
                    if (file_docx_extension.Contains(Path.GetExtension(docx.FileName).ToLower()))
                    {
                        var unique_docx_path = Guid.NewGuid() + Path.GetExtension(docx.FileName).ToLower();
                        var uploads_path = Path.Combine(_env.WebRootPath, "uploads", "file_attached");
                        var finalPath = Path.Combine(uploads_path, unique_docx_path);

                        using (var stream = new FileStream(finalPath, FileMode.Create))
                        {
                            await docx.CopyToAsync(stream);
                        }

                        updating_docx = $"/uploads/file_attached/${unique_docx_path}";
                    }
                    else
                    {
                        return BadRequest("Vui Lòng Tải lên file ảnh hợp lệ");
                    }
                }

                var lesson_ = new lessons()
                {
                    id_les = id_les,
                    id_cources = (update_Lesson_DTO.id_cources == null) ? lessons_updating.id_cources : update_Lesson_DTO.id_cources.Value,
                    title = (update_Lesson_DTO.title == null) ? lessons_updating.title : update_Lesson_DTO.title,
                    document_attached = updating_docx,
                    video = updating_video,
                    thoiluong = (update_Lesson_DTO.thoiluong == null) ? lessons_updating.thoiluong : update_Lesson_DTO.thoiluong.Value
                };

                var affected_row = await _coqRepository.Update_Lesson(id_les, lesson_);
                if (affected_row == 0)
                {
                    return BadRequest("Update thất bại ");
                }
                return Ok("Update thành công");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Phát sinh lỗi {ex.Message} khi update bài giảng");
            }
        }

        [HttpDelete("Delete_Lesson")]
        public async Task<ActionResult> Delete_Lesson(int id_les)
        {
            var affected_row = await _coqRepository.Delete_Lesson(id_les);
            if (affected_row == 0)
            {
                return BadRequest("Xóa không thành công");
            }
            return Ok("Xóa thành công");
        }

        [HttpGet("GetAllCourses")]
        public async Task<ActionResult<List<courses>>> GetAllCourse()
        {
            var list_course = await _coqRepository.GetAllCourse();
            if (list_course.Count == 0)
            {
                return BadRequest("Danh Sách Khóa Học rỗng");
            }
            return Ok(list_course);
        }
        [HttpGet("GetAllLesson")]
        public async Task<ActionResult<List<lessons>>> GetAll_Lesson()
        {
            var list_lesson = await _coqRepository.GetAll_Lesson();
            if (list_lesson.Count == 0)
            {
                return BadRequest("Danh Sách Khóa Học rỗng");
            }
            return Ok(list_lesson);
        }

        // khi nào ng dùng nhấn vào xem -> ok 
        [HttpGet("Get_Detail_Course")]
        public async Task<ActionResult<Detail_Course>> Get_Detail_of_Course(int id_cources)
        {
            var res = await _coqRepository.Get_Detail_of_Course(id_cources);
            if (res == null)
            {
                return BadRequest("Không tìm thấy chi tiết khóa học này");
            }
            return Ok(res);
        }
        [HttpGet("GetALL_Detail_Course")]
        public async Task<ActionResult<Detail_Course>> GetAll_Detail_of_Course()
        {
            var res = await _coqRepository.GetAll_Detail_of_Course();
            if (res.Count == 0)
            {
                return BadRequest("Danh Sách khóa học rỗng");
            }
            return Ok(res);
        }

        [HttpGet("Get_Detail_Course_User_registered")]
        public async Task<ActionResult<List<Course_User_registered>>> Get_Detail_Course_User_registered(int id_user)
        {
            var res = await _coqRepository.Get_Detail_Course_User_registered(id_user);
            if (res.Count == 0)
            {
                return BadRequest("Danh Sách khóa học rỗng");
            }
            return Ok(res);
        }

        [HttpGet("Get_Detail_Level_completion_ofCourse")]
        public async Task<ActionResult<Level_completion_Course>> Get_Detail_Level_completion_ofCourse(int id_cources)
        {
            try
            {
                var lcc = await _coqRepository.Get_Detail_Level_completion_ofCourse(id_cources);

                if (lcc == null)
                {
                    return BadRequest("Không thể truy cập được thông tin của khóa học này");
                }
                return Ok(lcc);
            }
            catch (Exception ex)
            {
                return StatusCode(400, ex.Message);
            }
        }
        [HttpGet("Detail_Coursecompleted_n_AllLesson_ofUser")]
        public async Task<ActionResult<List<Detail_Courses_n_Lessons_Completed>>> Detail_Coursecompleted_n_AllLesson_ofUser(int id_user)
        {
            var list_res = await _coqRepository.Detail_Coursecompleted_n_AllLesson_ofUser(id_user);
            if (list_res.Count == 0)
            {
                return BadRequest("Không thể tìm thấy thông tin khóa học và toàn bộ bài giảng liên quan");
            }
            return Ok(list_res);
        }
        
        [HttpGet("Get_User_Completed_the_most_lesson")]
        public async Task<ActionResult<users>> Get_user_completed_lessons_rank1()
        {
            var user = await _coqRepository.Get_user_completed_lessons_rank1();
            if (user == null)
            {
                return BadRequest("Không tìm thấy người dùng nào !");
            }
            return Ok(user);
        }
        [HttpGet("Get_User_Deposited_the_most")]
        public async Task<ActionResult<users>> Get_user_deposit_rank1()
        {
            var user = await _coqRepository.Get_user_deposit_rank1();
            if (user == null)
            {
                return BadRequest("Không tìm thấy người dùng nào !");
            }
            return Ok(user);
        }
        [HttpGet("Get_Course_registered_the_most")]
        public async Task<ActionResult<courses>> Get_courses_registered_rank1()
        {
            var course = await _coqRepository.Get_courses_registered_rank1();
            if (course == null)
            {
                return BadRequest("Không tìm thấy người dùng nào !");
            }
            return Ok(course);
        }
        [HttpGet("Get_top_5_Hot_Courses_by_Week")]
        public async Task<ActionResult<List<courses>>> Get_Top_5_Hot_course_by_Week()
        {
            var list_courses = await _coqRepository.Get_Top_5_Hot_course_by_Week();
            if(list_courses.Count > 0)
            {
                return Ok(list_courses);
            }
            return BadRequest("Chưa có khóa học nào để lấy top");
        }
        [HttpGet("Get_top_5_Hot_Courses_by_Month")]
        public async Task<ActionResult<List<courses>>> Get_Top_5_Hot_course_by_Month()
        {
            var list_courses = await _coqRepository.Get_Top_5_Hot_course_by_Month();
            if (list_courses.Count > 0)
            {
                return Ok(list_courses);
            }
            return BadRequest("Chưa có khóa học nào để lấy top");
        }
        [HttpGet("Get_top_5_Hot_Courses_by_Year")]
        public async Task<ActionResult<List<courses>>> Get_Top_5_Hot_course_by_Year()
        {
            var list_courses = await _coqRepository.Get_Top_5_Hot_course_by_Year();
            if (list_courses.Count > 0)
            {
                return Ok(list_courses);
            }
            return BadRequest("Chưa có khóa học nào để lấy top");
        }
        [HttpGet("Statistics_revenue_byDay")]
        public async Task<ActionResult<revenues>> Revenue_statistics_by_day(DateTime? dateTime)
        {
            var value_sta = await _coqRepository.revenue_statistics_by_day(dateTime);
            if(value_sta != null)
            {
                return Ok(value_sta);
            }
            return BadRequest("Không có kết quả thống kê");
        }
        [HttpGet("Statistics_revenue_byWeek")]
        public async Task<ActionResult<revenues>> Revenue_statistics_by_week(int w, int mm, int yyyy)
        {
            var value_sta = await _coqRepository.revenue_statistics_by_week(w,mm,yyyy);
            if (value_sta != null)
            {
                return Ok(value_sta);
            }
            return BadRequest("Không có kết quả thống kê");
        }
        [HttpGet("Statistics_revenue_byMonth")]
        public async Task<ActionResult<revenues>> Revenue_statistics_by_month(int mm, int yyyy)
        {
            var value_sta = await _coqRepository.revenue_statistics_by_month(mm,yyyy);
            if (value_sta != null)
            {
                return Ok(value_sta);
            }
            return BadRequest("Không có kết quả thống kê");
        }
        [HttpGet("Statistics_revenue_byYear")]
        public async Task<ActionResult<revenues>> Revenue_statistics_by_year(int yyyy)
        {
            var value_sta = await _coqRepository.revenue_statistics_by_year(yyyy);
            if (value_sta != null)
            {
                return Ok(value_sta);
            }
            return BadRequest("Không có kết quả thống kê");
        }
        [HttpGet("Average_study_week_statistics")]
        public async Task<ActionResult<Average_study>> Average_study_week_statistics(int w, int mm, int yyyy)
        {
            var res_sta = await _coqRepository.Average_study_week_statistics( w,  mm,  yyyy);
            if (res_sta != null)
            {
                return Ok(res_sta);
            }
            return BadRequest("Không có kết quả thống kê");
        }
        [HttpGet("Average_study_month_statistics")]
        public async Task<ActionResult<Average_study>> Average_study_month_statistics( int mm, int yyyy)
        {
            var res_sta = await _coqRepository.Average_study_month_statistics(mm, yyyy);
            if (res_sta != null)
            {
                return Ok(res_sta);
            }
            return BadRequest("Không có kết quả thống kê");
        }
        [HttpGet("Average_study_year_statistics")]
        public async Task<ActionResult<Average_study>> Average_study_year_statistics( int yyyy)
        {
            var res_sta = await _coqRepository.Average_study_year_statistics(yyyy);
            if (res_sta != null)
            {
                return Ok(res_sta);
            }
            return BadRequest("Không có kết quả thống kê");
        }
        [HttpGet("statistics_year_trans_byMonth")]
        public async Task<ActionResult<List<statistics_trans>>> statistics_month_trans( int mm, int yyyy)
        {
            var res_sta = await _coqRepository.statistics_month_trans(mm, yyyy);
            if (res_sta.Count != 0)
            {
                return Ok(res_sta);
            }
            return BadRequest("Không có kết quả thống kê nào");
        }
        [HttpGet("statistics_year_trans_byYear")]
        public async Task<ActionResult<List<statistics_trans>>> statistics_year_trans(int yyyy)
        {
            var res_sta = await _coqRepository.statistics_year_trans(yyyy);
            if (res_sta.Count != 0)
            {
                return Ok(res_sta);
            }
            return BadRequest("Không có kết quả thống kê nào");
        }

        [HttpGet("Compare_revenue_month_courses")]
        public async Task<ActionResult<List<revenue_Courses>>> Compare_revenue_month_courses(int mm,int yyyy)
        {
            var res_sta = await _coqRepository.Compare_revenue_month_courses(mm,yyyy);
            if (res_sta.Count != 0)
            {
                return Ok(res_sta);
            }
            return BadRequest("Không có kết quả thống kê nào");
        }
        [HttpGet("Compare_revenue_year_courses")]
        public async Task<ActionResult<List<revenue_Courses>>> Compare_revenue_year_courses(int yyyy)
        {
            var res_sta = await _coqRepository.Compare_revenue_year_courses(yyyy);
            if (res_sta.Count != 0)
            {
                return Ok(res_sta);
            }
            return BadRequest("Không có kết quả thống kê nào");
        }
        // Login Signup 

        [HttpGet("LogIn")]
        public async Task<ActionResult<users>> LogIn(string tk,string mk)
        {
            var user_login = await _coqRepository.LogIn(tk.Trim());
            if(user_login == null)
            {
                return BadRequest("Tài Khoản không tồn tại");
            }
            else
            {
                if(user_login.mk == mk.Trim())
                {
                    return Ok(user_login);
                }
                else
                {
                    return BadRequest("mật khẩu chưa chính xác vui lòng thử lại");
                }
            }
        }
        static bool CheckValidEmail(string email)
        {
            var pattern = @"(?:[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*|""(?:[\x01-\x08\x0b\x0c\x0e-\x1f\x21\x23-\x5b\x5d-\x7f]|\\[\x01-\x09\x0b\x0c\x0e-\x7f])*"")@(?:(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?|\[(?:(?:(2(5[0-5]|[0-4][0-9])|1[0-9][0-9]|[1-9]?[0-9]))\.){3}(?:(2(5[0-5]|[0-4][0-9])|1[0-9][0-9]|[1-9]?[0-9])|[a-z0-9-]*[a-z0-9]:(?:[\x01-\x08\x0b\x0c\x0e-\x1f\x21-\x5a\x53-\x7f]|\\[\x01-\x09\x0b\x0c\x0e-\x7f])+)\])";
            bool check = Regex.IsMatch(email, pattern, RegexOptions.IgnoreCase);
            return check;
        }
        static (Boolean is_valid,string message) CheckValidPassword(string password, int minLength = 8)
        {

            var hasLower = new Regex(@"[a-z]");
            var hasUpper = new Regex(@"[A-Z]");
            var hasDigit = new Regex(@"\d");
            var hasSpecial = new Regex(@"[!@#$%^&*()_+\-=\[\]{};':""\\|,.<>\/?]");

            var errors = new List<string>();
            if (password.Length < minLength)
                errors.Add($"Độ Dài mật khẩu Cần > {minLength}");

            if (!hasLower.IsMatch(password))
                errors.Add("ít nhất 1 chữ cái thường");

            if (!hasUpper.IsMatch(password))
                errors.Add("ít nhất 1 chữ cái hoa");

            if (!hasDigit.IsMatch(password))
                errors.Add("ít nhất 1 chữ số");

            if (!hasSpecial.IsMatch(password))
                errors.Add("ít nhất 1 ký tự đặc biệt");

            if (errors.Count > 0)
            {
                return (false, $"Mật Khẩu cần phải {string.Join(", ", errors)}"); 
            }
            else
            {
                return (true, "Mật khẩu hợp lệ");
            }
        }
        [HttpPost("SignUp")]
        public async Task<ActionResult> SignUp(string name_user, string tk, string mk, string re_enter_mk)
        {
            try
            {
                if(name_user.Trim() == null || tk.Trim() == null || mk.Trim() == null || re_enter_mk.Trim() == null)
                {
                    return BadRequest("Vui lòng nhập đầy đủ thông tin");
                }
                if (CheckValidEmail(tk))
                {
                    if (CheckValidPassword(mk).is_valid)
                    {
                        if(mk == re_enter_mk)
                        {
                            await _coqRepository.SignUp(name_user, tk, mk, re_enter_mk);
                            return Ok("Đăng Ký Thành Công");
                        }
                        else
                        {
                            return BadRequest("Nhập Lại Mật Khẩu chưa hợp lệ !");
                        }
                    }
                    else
                    {
                        return BadRequest(CheckValidPassword(mk).message);
                    }
                }
                else
                {
                    return BadRequest("Email chưa hợp lệ !");
                }
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
