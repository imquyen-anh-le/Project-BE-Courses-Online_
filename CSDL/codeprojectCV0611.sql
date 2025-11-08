-- CSDL và schema và các bảng 
using database online_learning_db
create schema sche_log

create type role_type as enum('user','admin')
create table users(
	id_user serial primary key,
	name_user varchar(200) not null,
	tk varchar(100) unique not null,
	mk varchar(100) not null,
	role role_type default 'user',
	balance numeric(12,2) check(balance >= 0) default 0,
	create_at timestamp default now()
)

create table courses(
	id_cources serial primary key,
	title text,
	describe text,
	price numeric(12,2),
	avt_cource text,
	registrations int,
	create_at timestamp default now()
)

create table lessons(
	id_les serial primary key,
	id_cources int not null,
	title text,
	document_attached text,
	video text,
	thoiluong interval
)

CREATE TABLE sche_log.system_log (
  s_log_id BIGSERIAL PRIMARY KEY,
  target_table TEXT,   -- bảng bị tdong      
  target_id BIGINT,    -- id tại bảng bị tác động 
  type_action_ TEXT NOT NULL, 
  old_value jsonb,
  new_value jsonb,        
  created_at TIMESTAMPTZ DEFAULT now()
);

create table sche_log.user_log(
	u_log_id BIGSERIAL PRIMARY KEY,
	id_user int references users(id_user),
	notify_ text,
	create_at timestamp default now()
);

create table Completed_course(
	id_com_cou serial primary key,
	id_cources int references courses(id_cources),
	id_user int references users(id_user),
	completed_at timestamp default now()
)

create table Completed_lesson(
	id_com_les serial primary key,
	id_les int references lessons(id_les),
	id_cources int references courses(id_cources),
	id_user int references users(id_user),
	completed_at timestamp default now()
)
create type status as enum('pending','success','cancel');
create table transaction_(
	id_tran serial primary key,
	id_user int references users(id_user),
	amount numeric(12,2) check(amount > 0),
	status_tran status default 'pending',
	tran_at timestamp default now()
)
create table handle_bank(
	id_bank serial primary key,
	id_tran int references transaction_(id_tran),
	action_ boolean, -- để chọn là xác nhận giao dịch hay 0 ? 
	cofirm_bank_at TIMESTAMP default now(),
	unique(id_tran,action_)
)
create table course_activated(
	id_cou_ac serial primary key,
	id_user int references users(id_user),
	id_cources int references courses(id_cources),
	active_at TIMESTAMP default now()
)

-- lấy ra các khóa học đã đăng ký và thông tin các bài học bên trong ( đã hoàn thành + chưa ht)
select c.*,l.id_les as id_les,l.id_cources,l.title,l.document_attached,l.video,l.thoiluong
case
	when exists(select 1 from Completed_lesson as cl where cl.id_les = l.id_les) then true
	else false
end as is_completed
from courses as c
join lessons as l
on c.id_cources = l.id_cources
where exists(select 1 from course_activated as ca 
where c.id_cources = ca.id_cources and id_user = @id_user)
-- Lấy những khóa học còn lại được nằm ở phần tất cả khóa hoc ( trừ những khóa đã đăng ký)
select * from courses as c
where not exists(select 1 from course_activated as ca 
where c.id_cources = ca.id_cources) and id_user = @id_user
-- Người dùng đã ht nhiều bài học nhất 
select b2.* from users as b2 join (
select id_user,count(*) as dem from Completed_lesson 
group by id_user) as b1
on b1.id_user = b2.id_user
order by b1.dem DESC
limit 1
-- Lấy ra người dùng nạp nhiều nhất vào hệ thống 
select * from users as b1 
where exists( select 1 from
(select t.id_user,sum(t.amount) as sum_deposit_money from transaction_ as t
join users as u
on t.id_user = u.id_user
where status_tran = 'success'
group by t.id_user
order by sum(t.amount)) as b2 where b1.id_user = b2.id_user)
-- khóa học nhiều ng học nhất
select * from courses
where registrations = (select Max(registrations) from courses)

-- [1] Nhóm Hàm Lấy ra top 5 khóa học hot 
-- theo tuần 
CREATE OR REPLACE FUNCTION get_top5_course_byWeek()
RETURNS TABLE(id_cources int, title text, price numeric, registrations int)
LANGUAGE plpgsql
AS
$$
DECLARE 
    start_week DATE;
    end_week DATE;
    current_date_val DATE := CURRENT_DATE;
BEGIN
    -- Tính tuần hiện tại (từ Thứ 2 đến Chủ Nhật)
    start_week := DATE_TRUNC('week', current_date_val)::DATE;
    end_week := start_week + INTERVAL '6 days';
    
    -- Nếu tuần nằm giữa 2 tháng, chỉ lấy phần trong tháng hiện tại
    IF EXTRACT(MONTH FROM start_week) != EXTRACT(MONTH FROM current_date_val) OR
       EXTRACT(YEAR FROM start_week) != EXTRACT(YEAR FROM current_date_val) THEN
        start_week := DATE_TRUNC('month', current_date_val)::DATE;
    END IF;
    
    IF EXTRACT(MONTH FROM end_week) != EXTRACT(MONTH FROM current_date_val) OR
       EXTRACT(YEAR FROM end_week) != EXTRACT(YEAR FROM current_date_val) THEN
        end_week := (DATE_TRUNC('month', current_date_val) + INTERVAL '1 month - 1 day')::DATE;
    END IF;

    RETURN QUERY 
    SELECT c.id_cources, c.title, c.price, c.registrations 
    FROM courses AS c
    JOIN course_activated AS ca ON c.id_cources = ca.id_cources
    WHERE ca.active_at::DATE BETWEEN start_week AND end_week
    ORDER BY c.registrations DESC
    LIMIT 5;
END;
$$;
-- theo thángtháng
create or replace function get_top5_course_byMonth()
returns TABLE(id_cources int, title text, price numeric, registrations int)
language plpgsql
as
$$
	declare 
		current_month int;
		current_year int;
	begin
		SELECT 
        EXTRACT(MONTH FROM NOW()),
        EXTRACT(YEAR FROM NOW())
    	INTO current_month, current_year;
		
		return query 
		select c.id_cources, c.title, c.price, c.registrations from courses as c
		join course_activated as ca
		on c.id_cources = ca.id_cources 
		where 
		EXTRACT(MONTH FROM ca.active_at) = current_month and
		EXTRACT(YEAR FROM ca.active_at) = current_year
		order by registrations DESC
		limit 5;
	end;
$$;
-- theo năm 
create or replace function get_top5_course_byYear()
returns TABLE(id_cources int, title text, price numeric, registrations int)
language plpgsql
as
$$
	declare 
		current_year int;
	begin
		SELECT 
        EXTRACT(YEAR FROM NOW())
    	INTO current_year;
		
		return query 
		select c.id_cources, c.title, c.price, c.registrations from courses as c
		join course_activated as ca
		on c.id_cources = ca.id_cources 
		where 
		EXTRACT(YEAR FROM ca.active_at) = current_year
		order by registrations DESC
		limit 5;
	end;
$$;

-- [2] Nhóm hàm thống kê doanh thu
create or replace function Revenue_statistics_byDay(
	target_date Date default now()
)
returns Table(date_tran Date,total_revenue numeric,quantity_tran bigint)
language plpgsql
as
$$
	beginx
		return query
		select tran_at::Date,
		COALESCE(sum(amount),0) as total_revenue,
		count(*) as quantity_tran 
		from transaction_
		where status_tran = 'success'
		group by tran_at::date
		having tran_at::date = target_date;
	end;
$$;

-- theo tháng 
create or replace function Revenue_statistics_byMonth(mm int,yyyy int)
returns table(date_tran date,total_revenue numeric,quantity_tran bigint)
language plpgsql
as
$$
	begin
		return query 
		select tran_at::Date,
		COALESCE(sum(amount),0) as total_revenue,
		count(*) as quantity_tran
		from transaction_
		where status_tran = 'success'
		group by tran_at::date
		having tran_at::date >= MAKE_DATE(yyyy, mm , 1)
		and tran_at::date < MAKE_DATE(yyyy ,mm ,1) + interval '1 month';
	end;
$$;
-- theo nămnăm
create or replace function Revenue_statistics_byYear(yyyy int)
returns table(date_tran date,total_revenue numeric,quantity_tran bigint)
language plpgsql
as
$$
	begin
		return query 
		select tran_at::date,
		COALESCE(sum(amount),0) as total_revenue,
		count(*) as quantity_tran
		from transaction_
		where status_tran = 'success'
		group by tran_at::date
		having tran_at::date >= MAKE_DATE(yyyy, 1 , 1)
		and tran_at::date < MAKE_DATE(yyyy ,1 ,1) + interval '1 year';
	end;
$$;
-- theo tuần 
CREATE OR REPLACE FUNCTION Revenue_statistics_byWeek(
    w INT, 
    mm INT DEFAULT EXTRACT(MONTH FROM CURRENT_DATE), 
    yyyy INT DEFAULT EXTRACT(YEAR FROM CURRENT_DATE)
)
RETURNS TABLE(
    total_revenue NUMERIC, 
    quantity_tran BIGINT,
    week_range TEXT
)
LANGUAGE plpgsql
AS $$
DECLARE
    start_date DATE;
    end_date DATE;
    next_month INT;
    next_year INT;
BEGIN
    IF w = 1 THEN
        start_date := MAKE_DATE(yyyy, mm, 1);
        end_date := MAKE_DATE(yyyy, mm, 7);
    ELSIF w = 2 THEN
        start_date := MAKE_DATE(yyyy, mm, 8);
        end_date := MAKE_DATE(yyyy, mm, 14);
    ELSIF w = 3 THEN
        start_date := MAKE_DATE(yyyy, mm, 15);
        end_date := MAKE_DATE(yyyy, mm, 21);
    ELSE 
        start_date := MAKE_DATE(yyyy, mm, 22);
        
        next_month := mm + 1;
        next_year := yyyy;
        IF next_month > 12 THEN
            next_month := 1;
            next_year := yyyy + 1;
        END IF;
        
        end_date := (MAKE_DATE(yyyy, mm, 1) + INTERVAL '1 month - 1 day')::DATE;
    END IF;

    RETURN QUERY 
    SELECT 
        COALESCE(SUM(amount), 0) as total_revenue,
        COUNT(*) as quantity_tran,
		format('%s - %s',start_date::date,end_date::date) as week_range
	    FROM transaction_
	    WHERE status_tran = 'success'
	    AND tran_at >= start_date
     	AND tran_at <= end_date;  -- Dùng <= để bao gồm cả ngày cuối
END;
$$;

--[3] Nhóm hàng thống kê giao dịch trog hệ thống 
-- theo tháng 
create function statistics_month_trans(mm int DEFAULT EXTRACT(MONTH FROM CURRENT_DATE),yyyy int DEFAULT EXTRACT(YEAR FROM CURRENT_DATE))
returns table(status_tran_ status,dem_ bigint)
language plpgsql
as
$$
	begin
		return query
		select status_tran,count(*) as dem
		from transaction_
		where tran_at >= MAKE_DATE(yyyy, mm,1)
		and tran_at < MAKE_DATE(yyyy, mm,1) + interval '1 month'
		group by status_tran;
	end;
$$;
-- theo năm
create or replace function statistics_year_trans(yyyy int DEFAULT EXTRACT(YEAR FROM CURRENT_DATE))
returns table(status_tran_ status,dem_ bigint)
language plpgsql
as
$$
	begin
		return query
		select status_tran,count(*) as dem
		from transaction_
		where tran_at >= MAKE_DATE(yyyy, 1,1)
		and tran_at < MAKE_DATE(yyyy, 1,1) + interval '1 year'
		group by status_tran;
	end;
$$;

-- [4] nhóm hàm so sánh doanh thu giữa các khóa học 
-- theo tháng 
create function Compare_revenue_month_courses(
	mm int DEFAULT EXTRACT(MONTH FROM CURRENT_DATE),
	yyyy int DEFAULT EXTRACT(YEAR FROM CURRENT_DATE)
)
returns table(id_cources_ int,title_ text,total_revenue numeric)
language plpgsql
as
$$
	begin
		return query
		select c.id_cources,c.title,sum(c.price) as total_revenue from course_activated as ca 
		join courses as c
		on ca.id_cources = c.id_cources
		where ca.active_at >= MAKE_DATE(yyyy, mm,1)
		and ca.active_at < MAKE_DATE(yyyy, mm,1) + interval '1 month'
		group by c.id_cources,c.title;
	end;
$$;
-- theo nămnăm
create function Compare_revenue_year_courses(
	yyyy int DEFAULT EXTRACT(YEAR FROM CURRENT_DATE)
)
returns table(id_cources_ int,title_ text,total_revenue numeric)
language plpgsql
as
$$
	begin
		return query
		select c.id_cources,c.title,sum(c.price) as total_revenue from course_activated as ca 
		join courses as c
		on ca.id_cources = c.id_cources
		where ca.active_at >= MAKE_DATE(yyyy, 1,1)
		and ca.active_at < MAKE_DATE(yyyy, 1,1) + interval '1 year'
		group by c.id_cources,c.title;
	end;
$$;

-- [5] nhóm hàm thống kê thời gian học trung bình của user
-- theo tuần 
create or replace function Average_study_week_statistics(
	w INT, 
    mm INT DEFAULT EXTRACT(MONTH FROM CURRENT_DATE), 
    yyyy INT DEFAULT EXTRACT(YEAR FROM CURRENT_DATE)
)
returns Table(id_user int,thoiluongavg numeric)
language plpgsql
as
$$
	declare 
		start_date DATE;
	    end_date DATE;
	    next_month INT;
	    next_year INT;
	begin
		IF w = 1 THEN
        start_date := MAKE_DATE(yyyy, mm, 1);
        end_date := MAKE_DATE(yyyy, mm, 7);
    ELSIF w = 2 THEN
        start_date := MAKE_DATE(yyyy, mm, 8);
        end_date := MAKE_DATE(yyyy, mm, 14);
    ELSIF w = 3 THEN
        start_date := MAKE_DATE(yyyy, mm, 15);
        end_date := MAKE_DATE(yyyy, mm, 21);
    ELSE 
        start_date := MAKE_DATE(yyyy, mm, 22);
        
        next_month := mm + 1;
        next_year := yyyy;
        IF next_month > 12 THEN
            next_month := 1;
            next_year := yyyy + 1;
        END IF;
        
        end_date := (MAKE_DATE(yyyy, mm, 1) + INTERVAL '1 month - 1 day')::DATE;
    END IF;

    RETURN QUERY 
    SELECT 
        cl.id_user,round(avg(c.thoiluong),2) as thoiluongavg from Completed_lesson as cl
		join lessons as c on cl.id_les = c.id_les
		where 
		cl.completed_at >= start_date
     	AND cl.completed_at <= end_date
		group by cl.id_user;
	end;
$$;

-- theo tháng 
create or replace function Average_study_month_statistics(
	mm INT DEFAULT EXTRACT(MONTH FROM CURRENT_DATE), 
    yyyy INT DEFAULT EXTRACT(YEAR FROM CURRENT_DATE)
)
returns Table(id_user int,thoiluongavg numeric)
language plpgsql
as
$$
	begin
		RETURN QUERY 
    	SELECT 
        cl.id_user,round(avg(c.thoiluong),2) as thoiluongavg from Completed_lesson as cl
		join lessons as c on cl.id_les = c.id_les
		where 
		cl.completed_at >= MAKE_DATE(yyyy,mm,1) 
     	AND cl.completed_at < MAKE_DATE(yyyy,mm,1) + interval '1 month'
		group by cl.id_user;
	end;
$$;
-- theo năm 
create function Average_study_year_statistics(
	yyyy INT DEFAULT EXTRACT(YEAR FROM CURRENT_DATE)
)
returns Table(id_user int,thoiluongavg numeric)
language plpgsql
as
$$
	begin
		RETURN QUERY 
	    	SELECT 
	        cl.id_user,round(avg(c.thoiluong),2) as thoiluongavg from Completed_lesson as cl
			join lessons as c on cl.id_les = c.id_les
			where 
			cl.completed_at >= MAKE_DATE(yyyy,1,1) 
	     	AND cl.completed_at < MAKE_DATE(yyyy,1,1) + interval '1 year'
			group by cl.id_user;
	end;
$$;

-- Trigger dùng để xử lý đối với bảng Lesson_Completion
create or replace function handle_Lesson_Completion()
returns trigger
language plpgsql
as
$$
	declare 
		id_cources_now int;
		id_user_now int;
		quantity_les_now int;
		total_quantity_les int;
	begin
		raise notice 'id_cources : %,id_user : %',NEW.id_cources,NEW.id_user;
		if TG_OP = 'INSERT' or TG_OP = 'UPDATE' then 
			id_cources_now := NEW.id_cources;
			id_user_now := NEW.id_user;
		else
			id_cources_now := OLD.id_cources;
			id_user_now := OLD.id_user;
		end if;
		
		with 
		qal0 as (
			select count(*) as dem from Completed_lesson
			where id_cources = id_cources_now and id_user = id_user_now
		),
		qal1 as (
			select count(*) as dem from lessons
			where id_cources = id_cources_now
		)
		SELECT qal0.dem, qal1.dem 
		INTO quantity_les_now, total_quantity_les
		FROM qal0, qal1;

		raise notice '_quantity_les_now : % ,_total_quantity_les : %,id_user_now = % , id_cources_now = %',quantity_les_now,total_quantity_les,id_user_now,id_cources_now;
	
		if TG_OP = 'INSERT' or TG_OP = 'UPDATE' then 
			if quantity_les_now = total_quantity_les then
				insert into Completed_course(id_cources,id_user)
				values(id_cources_now,id_user_now);
			elsif quantity_les_now < total_quantity_les then 
				if exists(select 1 from Completed_course where id_cources = id_cources_now and id_user = id_user_now) then
					delete from Completed_course
					where id_cources = id_cources_now and id_user = id_user_now;
				end if;
			end if;
		else
			if quantity_les_now < total_quantity_les then
				delete from Completed_course
				where id_cources = id_cources_now and id_user = id_user_now;
			end if;
		end if;
		RETURN null;
	end;
$$;

create or replace trigger handle_when_completion_lessons
after insert or update or delete
on Completed_lesson
for each row
execute function handle_Lesson_Completion();

-- Trigger dùng để xử lý giao dịch giả lập ở phía người dùng khi xác nhận nạp tiền ở bên thứ 3 - Ngân Hàng 

create or replace function handle_bank__()
returns trigger
language plpgsql
as
$$
	declare 
		checktime TIMESTAMP;
		amount_money numeric(12 ,2);
		id_user_deposit int;
	begin
		if not exists(select 1 from transaction_ where id_tran = NEW.id_tran and status_tran = 'pending') then
			raise notice 'Không thể xử lý giao dịch này !';
			return null;
		end if;
		
		select tran_at,amount,id_user 
		into checktime,amount_money,id_user_deposit 
		from transaction_ where id_tran = NEW.id_tran;
		
		if NEW.action_ = true then
			if extract(epoch from (NEW.cofirm_bank_at - checktime))/60 <= 10 then 
				update users
				set balance = balance + amount_money
				where id_user = id_user_deposit;

				insert into sche_log.user_log(id_user,notify_)
				values(id_user_deposit,FORMAT('Nạp Thành Công : %s vào tài khoản ',amount_money));

			else 
				raise notice 'Giao dịch đã hết hạn';
				update transaction_ 
				set status_tran = 'cancel'
				where id_tran = NEW.id_tran;

				insert into sche_log.user_log(id_user,notify_)
				values(id_user_deposit,FORMAT('Giao dịch đã bị hủy'));
			end if;
		else
			update transaction_ 
			set status_tran = 'cancel'
			where id_tran = NEW.id_tran;

			insert into sche_log.user_log(id_user,notify_)
			values(id_user_deposit,FORMAT('Giao dịch đã bị hủy'));
		end if;

		return NEW;
	end;
$$;

create trigger recharge_simulation
before insert
on handle_bank
for each row
execute function handle_bank__();

-- Trigger dùng để kích hoạt đăng ký khóa học và trừ tiền người dùng 

create function activing_course()
returns trigger
language plpgsql
as
$$
	declare 
		balance_user numeric(12 ,2);
		price_course_new numeric(12 ,2);
		price_course_old numeric(12 ,2);
		id_user_old int;
		id_user_now int;
		id_course_old int;
		id_course_now int;
		title_course text;
	begin
		if TG_OP = 'INSERT' then
			id_user_now := NEW.id_user;
			id_course_now := NEW.id_cources;

			select price,title into price_course_new,title_course 
			from courses where id_cources = id_course_now;

			select balance into balance_user from users where id_user = id_user_now;
		elsif TG_OP = 'UPDATE' then
			id_user_now := NEW.id_user;
			id_course_now := NEW.id_cources;
			id_user_old := OLD.id_user;
			id_course_old := OLD.id_cources;

			select price,title into price_course_new,title_course 
			from courses where id_cources = id_course_now;

			select price into price_course_old 
			from courses where id_cources = id_course_old;

			select balance into balance_user from users where id_user = id_user_now;
		else
			id_user_old := OLD.id_user;
			id_course_old := OLD.id_cources;

			select price,title into price_course_old,title_course
			from courses where id_cources = id_course_old;

			select balance into balance_user from users where id_user = id_user_old;
		end if;
		

		if TG_OP = 'INSERT' then 
			if balance_user > price_course_new then
				update users
				set balance = balance - price_course_new
				where id_user = id_user_now;

				update courses
				set registrations = registrations + 1
				where id_cources = NEW.id_cources
				
				insert into sche_log.user_log(id_user,notify_)
				values(id_user_now,FORMAT('Đăng ký thành công khóa học : %s',title_course));

				insert into sche_log.system_log(target_table,target_id,type_action_,new_value)
				values('course_activated',NEW.id_cou_ac,'INSERT',row_to_json(NEW));
				
				return NEW;
			end if;
			RAISE EXCEPTION 'Số dư không đủ';
		elsif TG_OP = 'UPDATE' then
			if (balance_user + (price_course_old - price_course_new)) > 0 then
				update users
				set balance = balance + (price_course_old - price_course_new)
				where id_user = id_user_now; 

				update courses
				set registrations = registrations + 1
				where id_cources = NEW.id_cources

				update courses
				set registrations = registrations - 1
				where id_cources = OLD.id_cources

				insert into sche_log.user_log(id_user,notify_)
				values(id_user_now,FORMAT('Sửa thành công sang khóa học : %s',title_course));

				insert into sche_log.system_log(target_table,target_id,type_action_,old_value,new_value)
				values('course_activated',NEW.id_cou_ac,'UPDATE',row_to_json(OLD),row_to_json(NEW));
				
				return NEW;
			end if;
			RAISE EXCEPTION 'Số dư không đủ';
		else
			update users
			set balance = balance + price_course_old
			where id_user = id_user_old; 

			update courses
			set registrations = registrations - 1
			where id_cources = OLD.id_cources
		
			insert into sche_log.user_log(id_user,notify_)
			values(id_user_old,FORMAT('Đã Hủy đang ký khóa học : %s',title_course));

			insert into sche_log.system_log(target_table,target_id,type_action_,old_value)
			values('course_activated',OLD.id_cou_ac,'DELETE',row_to_json(OLD));

			return OLD;
		end if;
	end;
$$;

create trigger buy_course
before insert or delete or update
on course_activated
for each row
execute function activing_course();

-- Làm chức năng đăng ký 
-- đăng ký 
create function sign_up(name_user_ text,tk_ text,mk_ text,accept_mk text)
returns boolean 
language plpgsql
as
$$
	declare 
		id_user_ int;
	begin
		if exists(select 1 from users where tk = tk_) then
			raise EXCEPTION 'Tài Khoản Đã Tồn Tại';
		end if;

		if accept_mk = mk_ then 
			insert into users(name_user,tk,mk,balance)
			values(name_user_,tk_,mk_,0);
			return true;
		else 
			raise EXCEPTION 'vui lòng nhập lại đúng mật khẩu';
		end if;

		return false;
	end;
$$;
-- Làm chức năng đăng nhập  
CREATE OR REPLACE FUNCTION log_in(tk_ TEXT, mk_ TEXT)
RETURNS TABLE(
    id_user INT,
    name_user TEXT, 
    tk TEXT,
    role TEXT,
    balance NUMERIC,
    create_at TIMESTAMP
)
LANGUAGE plpgsql
AS $$
BEGIN
    
    IF NOT EXISTS(
        SELECT 1 FROM users 
        WHERE tk = tk_ AND mk = mk_
    ) THEN
       
        IF NOT EXISTS(SELECT 1 FROM users WHERE tk = tk_) THEN
            RAISE EXCEPTION 'Tài khoản không tồn tại';
        ELSE
            RAISE EXCEPTION 'Mật khẩu không chính xác';
        END IF;
    END IF;

    RETURN QUERY
    SELECT 
        u.id_user,
        u.name_user,
        u.tk,
        u.role::TEXT,
        u.balance,
        u.create_at
    FROM users u
    WHERE u.tk = tk_ AND u.mk = mk_;
END;
$$;
