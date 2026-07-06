using AI_asedQuizApplication.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Reflection.Metadata;
using System.Runtime.InteropServices.JavaScript;
using System.Xml;
using System.Xml.Linq;
using static System.Formats.Asn1.AsnWriter;

namespace AI_asedQuizApplication.Controllers
{
    public class QuizController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult MainEntryPage()
        {
            return View("MainPage");
        }

        [HttpGet]
        public IActionResult showLoginPageUser()
        {
            return View("Login");
        }
        [HttpGet]
        public IActionResult showPage()
        {
            return View("QuestionGenerate");
        }

        [HttpPost]
        public JsonResult submitData(String QuizName, String StartDate, String EndDate, String StartTime, String EndTime, String QuizCode, String email)
        {
            bool flag=false;

            try
            {
                SqlConnection con = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=QuizAppDatabase;Integrated Security=True;");
                con.Open();
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType=CommandType.Text;
                cmd.CommandText= "select QuizName from [QuizInformation] where QuizCode =@QuizCode";
                cmd.Parameters.AddWithValue("@QuizCode", QuizCode);
                SqlDataReader reder = cmd.ExecuteReader();
                if(reder.Read())
                {
                    flag = false;
                }
                else
                {
                    cmd.Parameters.Clear();
                    reder.Close();
                    flag = true;

                    // insert data
                    cmd.CommandText = "insert into [QuizInformation] (QuizName,StartDate,EndDate,StartTime,EndTime,QuizCode,Adminemail) values(@QuizName,@StartDate,@EndDate,@StartTime,@EndTime,@QuizCode,@email)";
                    cmd.Parameters.AddWithValue("@QuizName", QuizName);
                    cmd.Parameters.AddWithValue("@StartDate", StartDate);
                    cmd.Parameters.AddWithValue("@EndDate", EndDate);
                    cmd.Parameters.AddWithValue("@StartTime", StartTime);
                    cmd.Parameters.AddWithValue("@EndTime", EndTime);
                    cmd.Parameters.AddWithValue("@QuizCode", QuizCode);
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.ExecuteNonQuery();
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex);
            }
            return Json(new { flag=flag});
        }

        [HttpPost]
        public JsonResult saveQuestion(String Question, String Option1, String Option2, String Option3, String Option4, String Answer,String QuizCode,String email)
        {
           bool flag = false;
           try
           {
                SqlConnection con = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=QuizAppDatabase;Integrated Security=True;");
                con.Open();
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "insert into [QuizQuestion] (QuizCode,Question,Option1,Option2,Option3,Option4,Answer,adminemail) values(@QuizCode,@Question,@Option1,@Option2,@Option3,@Option4,@Answer,@email)";
                cmd.Parameters.AddWithValue("@QuizCode", QuizCode);
                cmd.Parameters.AddWithValue("@Question", Question);
                cmd.Parameters.AddWithValue("@Option1", Option1);
                cmd.Parameters.AddWithValue("@Option2", Option2);
                cmd.Parameters.AddWithValue("@Option3", Option3);
                cmd.Parameters.AddWithValue("@Option4", Option4);
                cmd.Parameters.AddWithValue("@Answer", Answer);
                cmd.Parameters.AddWithValue("@email", email);
                cmd.ExecuteNonQuery();
                cmd.Parameters.Clear();
                flag = true;
            }
           catch (Exception ex)
            {
                flag = false;
               Console.WriteLine(ex);
            }
            return Json(new { flag=flag });
        }

        [HttpGet]
        public ActionResult showHistory(String email)
        {
            List<QuestionSet> o = new List<QuestionSet>();
            try
            {
                SqlConnection con = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=QuizAppDatabase;Integrated Security=True;");
                con.Open();
                SqlCommand cmd=con.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "select QuizCode,QuizName,StartDate,EndDate,StartTime,EndTime from [QuizInformation] where Adminemail=@email";
                cmd.Parameters.AddWithValue("@email", email);
                SqlDataReader reader=cmd.ExecuteReader();
                while(reader.Read())
                {
                    QuestionSet obj=new QuestionSet();
                    obj.QuizCode = reader["QuizCode"].ToString();
                    obj.QuizName = reader["QuizName"].ToString();
                    obj.StartDate = reader["StartDate"].ToString();
                    obj.EndDate= reader["EndDate"].ToString();
                    obj.StartTime= reader["StartTime"].ToString();
                    obj.EndTime= reader["EndTime"].ToString();
                    o.Add(obj);
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return View("QuizHistory",o);
        }

        [HttpPost]
        public JsonResult updateSchedule(String Code, String Sdate, String Edate, String Stime, String Etime)
        {
            bool flag =false;
            try
            {
                SqlConnection con = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=QuizAppDatabase;Integrated Security=True;");
                con.Open();
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "UPDATE [QuizInformation] SET StartDate = @Sdate,EndDate = @Edate,StartTime = @Stime,EndTime = @Etime WHERE QuizCode = @Code";
                cmd.Parameters.AddWithValue("@Sdate", Sdate);
                cmd.Parameters.AddWithValue("@Edate", Edate);
                cmd.Parameters.AddWithValue("@Stime", Stime);
                cmd.Parameters.AddWithValue("@Etime", Etime);
                cmd.Parameters.AddWithValue("@Code", Code);
                cmd.ExecuteNonQuery();
                flag = true;
            }
            catch(Exception ex)
            {
                flag =false; 
                Console.WriteLine(ex);
            }
            return Json(new { flag = flag }) ;
        }

       
        [HttpGet]
        public ActionResult showDetail(String code)
        {
            ViewBag.QuizCode = code;

            // Quiz Detail
            try
            {
                SqlConnection con = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=QuizAppDatabase;Integrated Security=True;");
                con.Open();
                SqlCommand cmd=con.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "select * from [QuizInformation] where QuizCode=@MainQuizCodeVariable";
                cmd.Parameters.AddWithValue("@MainQuizCodeVariable", code);
                SqlDataReader reader = cmd.ExecuteReader();
                if(reader.Read())
                {
                    ViewBag.name = reader["QuizName"].ToString();
                    ViewBag.sdate = reader["StartDate"].ToString();
                    ViewBag.edate = reader["EndDate"].ToString();
                    ViewBag.stime = reader["StartTime"].ToString();
                    ViewBag.etime = reader["EndTime"].ToString();
                    ViewBag.code = reader["QuizCode"].ToString();
                }
                reader.Close();
                cmd.Parameters.Clear();
            }
            catch(Exception ex)
            {
                Console.Write(ex.ToString());
            }

            // Quiz Question
            List<QuizQustionSetShow> o = new List<QuizQustionSetShow>();

            try
            {
                SqlConnection con = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=QuizAppDatabase;Integrated Security=True;");
                con.Open();
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "select * from [QuizQuestion] where QuizCode=@MainQuizCodeVariable";
                cmd.Parameters.AddWithValue("@MainQuizCodeVariable", code);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    QuizQustionSetShow obj = new QuizQustionSetShow();
                    obj.question = reader["Question"].ToString();
                    obj.option1 = reader["Option1"].ToString();
                    obj.option2 = reader["Option2"].ToString();
                    obj.option3 = reader["Option3"].ToString();
                    obj.option4 = reader["Option4"].ToString();
                    obj.answer = reader["Answer"].ToString();

                    o.Add(obj);
                }
                reader.Close();
                cmd.Parameters.Clear();
            }
            catch (Exception ex)
            {
                Console.Write(ex.ToString());
            }

            return View("QuizDetailShow",o);
        }

        // sign up opening
        public IActionResult signupOpen()
        {
            return View("SignUp");
        }

        [HttpPost]
        public JsonResult saveInDataBaseSignUpData(string rollno,string email,string name,string password)
        {
            bool emailFlag = false;
            bool rollFlag = false;

            // email check
            try
            {
                SqlConnection con = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=QuizAppDatabase;Integrated Security=True;");
                con.Open();
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "select useremail from [SignUp] where useremail=@email";
                cmd.Parameters.AddWithValue("@email", email);
                SqlDataReader reader=cmd.ExecuteReader();
                if(reader.Read())
                {
                    emailFlag = true;
                }
                else
                {
                    emailFlag = false;
                }
                reader.Close();
                cmd.Parameters.Clear();
            }
            catch(Exception ex)
            {
                Console.Write(ex.ToString());
            }

            // roll check
            try
            {
                SqlConnection con = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=QuizAppDatabase;Integrated Security=True;");
                con.Open();
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "select rollno from [SignUp] where rollno=@rollno";
                cmd.Parameters.AddWithValue("@rollno",rollno);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    rollFlag = true;
                }
                else
                {
                    rollFlag = false;
                }
                reader.Close();
                cmd.Parameters.Clear();
            }
            catch (Exception ex)
            {
                Console.Write(ex.ToString());
            }

            // both check final insertion
            if(rollFlag==false && emailFlag==false)
            {
                try
                {
                    SqlConnection con = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=QuizAppDatabase;Integrated Security=True;");
                    con.Open();
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "insert into [SignUp] (username,useremail,password,rollno) values (@name,@email,@password,@rollno)";
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@password", password);
                    cmd.Parameters.AddWithValue("@rollno", rollno);
                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    Console.Write(ex.ToString());
                }
                return Json(new { roll = rollFlag, email = emailFlag });
            }
            else
            {
                return Json(new { roll = rollFlag, email = emailFlag});
            }
        }

        [HttpGet]
        public IActionResult showLoginPage()
        {
            return View("AdminLogin");
        }


        // Login
        [HttpPost]
        public IActionResult showDesiredPage(Login obj)
        {

            // flgs
            bool userflag = false;   // this flag ensure user allredy registed or not
            bool codeflag = false;   // check quiz exist or not
            bool timeflag = false;   // check if quiz is valid then it can still on time
            bool repeatresponsenotallow = false; // in case user allready response then again cannot give response

            // data container
            List<QuizQustionSetShow> listquiz = new List<QuizQustionSetShow>();

            // get current date and time
            DateTime now = DateTime.Now;
            DateTime Cdate = now.Date;
            TimeSpan Ctime = now.TimeOfDay;



            if (ModelState.IsValid)
            {
                //get data
                string email = obj.email.Trim();
                string pass = obj.password.Trim();
                string code = obj.code.Trim();


                // make sure user signup allready
                try
                {

                    SqlConnection con = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=QuizAppDatabase;Integrated Security=True;");
                    con.Open();
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "select useremail,password,username,rollno from [SignUp] where useremail=@email and password=@pass";
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@pass", pass);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        String Uname = reader["username"].ToString();
                        String Uemail = reader["useremail"].ToString();
                        String Uroll = reader["rollno"].ToString();

                        ViewBag.UserName = Uname;
                        ViewBag.UserEmail = Uemail;
                        ViewBag.UserRoll = Uroll;

                        userflag = true;
                    }
                    else
                    {
                        userflag = false;
                    }
                    cmd.Parameters.Clear();
                    reader.Close();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.ToString());
                }

                // Make sure quiz exist
                try
                {
                    SqlConnection con = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=QuizAppDatabase;Integrated Security=True;");
                    con.Open();
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "select QuizCode,StartDate,EndDate,StartTime,EndTime from [QuizInformation] where QuizCode=@code";
                    cmd.Parameters.AddWithValue("@code", code);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        codeflag = true;
                        // make sure on time
                        DateTime Sdate = DateTime.Parse(reader["StartDate"].ToString());
                        DateTime Edate = DateTime.Parse(reader["EndDate"].ToString());
                        TimeSpan Stime = TimeSpan.Parse(reader["StartTime"].ToString());
                        TimeSpan Etime = TimeSpan.Parse(reader["EndTime"].ToString());

                        if (((Cdate > Sdate && Cdate < Edate) || (Cdate == Sdate && Cdate == Edate && Ctime >= Stime && Ctime <= Etime) || (Cdate == Sdate && Ctime >= Stime && Sdate != Edate) || (Cdate == Edate && Ctime <= Etime && Sdate != Edate)))
                        {
                            timeflag = true;
                            ViewBag.QuizCode = code;
                        }
                        else
                        {
                            timeflag = false;
                        }
                    }
                    else
                    {
                        codeflag = false;
                    }
                    cmd.Parameters.Clear();
                    reader.Close();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.ToString());
                }


                // check repeat response
                try
                {
                    SqlConnection con = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=QuizAppDatabase;Integrated Security=True;");
                    con.Open();
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "select email,quizcode from [QuizResponse] where email=@email and quizcode=@code";
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@code", code);
                    SqlDataReader reader = cmd.ExecuteReader(); 
                    if (reader.Read())
                    {
                        repeatresponsenotallow = false;
                    }
                    else
                    {
                        repeatresponsenotallow = true;
                    }
                }
                catch(Exception ex)
                {
                    Console.WriteLine(ex.ToString());
                }


                // return view
                if (userflag == false)
                {
                    // user not exist view return
                    return View("UserNotExist");
                }
                else if (codeflag == false)
                {
                    // quiz not exits
                    return View("QuizNotExist");
                }
                else if (timeflag == false)
                {
                    // Quiz reponse closed
                    return View("QuizResponseClosed");
                }
                else if(repeatresponsenotallow == false)
                {
                    // All ready response
                    return View("AllReadyResponse");
                }
                else
                {
                    try
                    {
                        SqlConnection con = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=QuizAppDatabase;Integrated Security=True;");
                        con.Open();
                        SqlCommand cmd = con.CreateCommand();
                        cmd.CommandType = CommandType.Text;
                        cmd.CommandText = "select Question,Option1,Option2,Option3,Option4,Answer from [QuizQuestion] where QuizCode=@code";
                        cmd.Parameters.AddWithValue("@code", code);
                        SqlDataReader reader = cmd.ExecuteReader();
                        while (reader.Read())
                        {
                            QuizQustionSetShow qlist = new QuizQustionSetShow();
                            qlist.question = reader["Question"].ToString();
                            qlist.option1 = reader["Option1"].ToString();
                            qlist.option2 = reader["Option2"].ToString();
                            qlist.option3 = reader["Option3"].ToString();
                            qlist.option4 = reader["Option4"].ToString();
                            qlist.answer = reader["Answer"].ToString();

                            listquiz.Add(qlist);
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.ToString());
                    }

                    // every thing fine show question
                    return View("QuetionPaper", listquiz);
                }
            }
            else
            { 
                return View("Login");
            }
        }




        [HttpPost]
        public JsonResult SaveRespnse(string username, string useremail, string userroll, string quizcode , string score)
        {
            bool successFlag = false;

            String AdminEmail = "";
            // first we fetch admin email via quiz code 
            try
            {
                SqlConnection con = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=QuizAppDatabase;Integrated Security=True;");
                con.Open();
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "select Adminemail from [QuizInformation] where QuizCode=@quizcode";
                cmd.Parameters.AddWithValue("@quizcode", quizcode);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    AdminEmail = reader["Adminemail"].ToString() ;
                }
                reader.Close();
                cmd.Parameters.Clear();
            }
            catch(Exception ex)
            {
                Console.WriteLine (ex.ToString());
            }

            try
            {
                SqlConnection con = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=QuizAppDatabase;Integrated Security=True;");
                con.Open();
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "insert into [QuizResponse] (rollno,name,email,score,quizcode,adminemail) values(@userroll,@username,@useremail,@score,@quizcode,@AdminEmail)";
                cmd.Parameters.AddWithValue("@userroll", userroll);
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@useremail", useremail);
                cmd.Parameters.AddWithValue("@score", score);
                cmd.Parameters.AddWithValue("@quizcode", quizcode);
                cmd.Parameters.AddWithValue("@AdminEmail", AdminEmail);
                cmd.ExecuteNonQuery();

                successFlag = true;
            }
            catch (Exception ex)
            {
                successFlag = false;
                Console.WriteLine(ex.ToString());
            }
            return Json(new {flag = successFlag });
        }

        [HttpGet]
        public IActionResult submissionSuccess()
        {
            return View("SubmissionSuccess");
        }


        // show admin singup page

        [HttpGet]
        public IActionResult showAdminSignUp()
        {
            return View("AdminSignUp");
        }
        // admin working signup save database

        [HttpPost]
        public JsonResult saveInDataBaseAdminSignUpData(String Aemail, String Aname, String Apassword, String Asubject)
        {
            bool Eflag=false;

            try
            {
                SqlConnection con = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=QuizAppDatabase;Integrated Security=True;");
                con.Open();
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "select email from [AdminSignup] where email=@Aemail";
                cmd.Parameters.AddWithValue("@Aemail", Aemail);
                SqlDataReader reader = cmd.ExecuteReader();
                if(reader.Read())
                {
                    Eflag = false;
                }
                else
                {
                    Eflag = true;
                }
                reader.Close();
                cmd.Parameters.Clear();
            }
            catch (Exception ex) { 
                Console.WriteLine(ex.ToString());
            }

            // if email not exist
            if(Eflag==true)
            {
                try
                {
                    SqlConnection con = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=QuizAppDatabase;Integrated Security=True;");
                    con.Open();
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "insert into [AdminSignup] (email,password,name,subject) values (@Aemail,@Apassword,@Aname,@Asubject)";
                    cmd.Parameters.AddWithValue("@Aemail", Aemail);
                    cmd.Parameters.AddWithValue("@Apassword", Apassword);
                    cmd.Parameters.AddWithValue("@Aname", Aname);
                    cmd.Parameters.AddWithValue("@Asubject", Asubject);
                    cmd.ExecuteNonQuery();
                    cmd.Parameters.Clear();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.ToString());
                }
                return Json(new {flag= Eflag});
            }
            else
            {
                return Json(new { flag = Eflag });
            }
        }

        // server admin login page
        [HttpGet]
        public IActionResult showAdminLoginPage() 
        { 
            return View("AdminLogin");
        }

        // admin login check from database
        [HttpPost]
        public JsonResult AdminLoginCheck(String email,String password)
        {
            bool foundingFlag = false;

            try
            {
                SqlConnection con = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=QuizAppDatabase;Integrated Security=True;");
                con.Open();
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "select email,password from [AdminSignup] where email=@email and password=@password";
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@password", password);
                SqlDataReader reader = cmd.ExecuteReader();
                if(reader.Read())
                {
                    foundingFlag = true;
                }
                else
                {
                    foundingFlag = false;
                }
                reader.Close();
                cmd.Parameters.Clear();
            }
            catch(Exception ex)
            {
                foundingFlag = false;
                Console.WriteLine(ex.ToString());
            }
            return Json(new { flag = foundingFlag });
        }

        [HttpGet]
        public IActionResult showResponsePage()
        {
            return View("StudentResponse");
        }
        [HttpPost]
        public JsonResult StudentResponseData(String email,String code)
        {
            List< StudentResponse> obj= new List< StudentResponse>();
            try
            {
                SqlConnection con = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=QuizAppDatabase;Integrated Security=True;");
                con.Open();
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "select rollno,name,email,score from [QuizResponse] where adminemail=@email and quizcode=@code";
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@code", code);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    StudentResponse o=new StudentResponse();
                    o.rollno = reader["rollno"].ToString();
                    o.name = reader["name"].ToString();
                    o.email = reader["email"].ToString();
                    o.score = reader["score"].ToString();

                    obj.Add(o);
                }
                reader.Close();
                cmd.Parameters.Clear();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            return Json(new { Responseobject = obj });
        }

        [HttpPost]
        public JsonResult DeleteQuizRecord(string code)
        {

            // quiz info
            try
            {
                SqlConnection con = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=QuizAppDatabase;Integrated Security=True;");
                con.Open();
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "delete from [QuizInformation] where QuizCode=@code";
                cmd.Parameters.AddWithValue("@code", code);
                cmd.ExecuteNonQuery();
                cmd.Parameters.Clear();
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            // quiz question
            try
            {
                SqlConnection con = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=QuizAppDatabase;Integrated Security=True;");
                con.Open();
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "delete from [QuizQuestion] where QuizCode=@code";
                cmd.Parameters.AddWithValue("@code", code);
                cmd.ExecuteNonQuery();
                cmd.Parameters.Clear();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }

            // student quiz response
            try
            {
                SqlConnection con = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=QuizAppDatabase;Integrated Security=True;");
                con.Open();
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "delete from [QuizResponse] where quizcode=@code";
                cmd.Parameters.AddWithValue("@code", code);
                cmd.ExecuteNonQuery();
                cmd.Parameters.Clear();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }

            return Json(null);
        }

        [HttpPost]
        public JsonResult deleteStudentResponse(String RollNumber,String Code)
        {
            try
            {
                SqlConnection con = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=QuizAppDatabase;Integrated Security=True;");
                con.Open();
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "delete from [QuizResponse] where quizcode=@Code and rollno=@RollNumber";
                cmd.Parameters.AddWithValue("@Code", Code);
                cmd.Parameters.AddWithValue("@RollNumber", RollNumber);
                cmd.ExecuteNonQuery();
                cmd.Parameters.Clear();
            }
            catch(Exception e)
            {
                Console.WriteLine(e.ToString());
            }
            return Json(new { flag = true });
        }
    }
}
