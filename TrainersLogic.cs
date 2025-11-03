using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using Pankaj_GymX.Models;
using Pankaj_GymX.Models.ContactUs;
using Pankaj_GymX.Models.Users;
using System.Data;
using System.Data.SqlClient;

namespace Pankaj_GymX
{
    public class TrainersLogic
    {
        private readonly string _connectionString;

        public TrainersLogic(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("Trainers");
        }

        private SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }


        public List<ListOfTrainers> ListOfTrainers()
        {
            List<ListOfTrainers> listOfTrainersobj = new List<ListOfTrainers>();
            try
            {
                SqlConnection con = GetConnection();
                SqlCommand cmd = new SqlCommand("ListOfTrainer", con);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                foreach (DataRow dr in dt.Rows)
                {
                    ListOfTrainers listOfTrainers = new ListOfTrainers()
                    {
                        TrainerID = Convert.ToInt32(dr["TrainerID"]),
                        Name = Convert.ToString(dr["Name"]),
                        Bio = Convert.ToString(dr["Bio"]),
                        Age = Convert.ToInt32(dr["Age"]),
                        Experience = Convert.ToString(dr["Experience"]),
                        ImagePath = Convert.ToString(dr["ImagePath"]),
                        Email = Convert.ToString(dr["Email"]),

                    };
                    listOfTrainersobj.Add(listOfTrainers);

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return listOfTrainersobj;
        }

        public void InsertTrainers(InsertOfTrainers trainersobj)
        {
            using (SqlConnection con = GetConnection())
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("InsertTrainer", con);

                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Name", trainersobj.Name);
                    cmd.Parameters.AddWithValue("@Bio", trainersobj.Bio);
                    cmd.Parameters.AddWithValue("@Age", trainersobj.Age);
                    cmd.Parameters.AddWithValue("@Experience", trainersobj.Experience);
                    cmd.Parameters.AddWithValue("@ImagePath", trainersobj.ImagePath);
                    cmd.Parameters.AddWithValue("@Email", trainersobj.Email);


                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
                catch (Exception ex)
                {
                    throw ex;
                }



            }
        }



        public void InsertOfUsers(RegisterOfUsers registerOfUsersobj)
        {
            using (SqlConnection con = GetConnection())
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("InsertOfUser_SP", con);

                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@FullName", registerOfUsersobj.FullName);
                    cmd.Parameters.AddWithValue("@Email", registerOfUsersobj.Email);
                    cmd.Parameters.AddWithValue("@Password", registerOfUsersobj.Password);
                    cmd.Parameters.AddWithValue("@PhoneNumber", registerOfUsersobj.PhoneNumber);
                    cmd.Parameters.AddWithValue("@Gender", registerOfUsersobj.Gender);
                    cmd.Parameters.AddWithValue("@DOB", registerOfUsersobj.DOB);


                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
                catch (Exception ex)
                {
                    throw ex;
                }

            }
        }


        public List<LogInUsers> ListOfUsers()
        {
            List<LogInUsers> ListOfUsersobj = new List<LogInUsers>();
            try
            {
                SqlConnection con = GetConnection();
                SqlCommand cmd = new SqlCommand("ListOfUser_SP", con);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                foreach (DataRow dr in dt.Rows)
                {
                    LogInUsers listOfUsers = new LogInUsers()
                    {
                        Email = Convert.ToString(dr["Email"]),
                        Password = Convert.ToString(dr["Password"]),


                    };
                    ListOfUsersobj.Add(listOfUsers);

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return ListOfUsersobj;
        }

        public bool ValidateUser(string email, string password)
        {
            using (SqlConnection conn = GetConnection())
            {
                SqlCommand cmd = new SqlCommand("LoginUser_SP", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Password", password);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                return reader.HasRows; // returns true if login successful
            }
        }

        public string GetUserNameByEmailId(string Email)
        {
            string UserName = String.Empty;
            try
            {
                SqlConnection con = GetConnection();
                SqlCommand cmd = new SqlCommand("GetUserNameByEmailId_SP", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Email", Email);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                foreach (DataRow dr in dt.Rows)
                {
                    UserName = dr["FullName"].ToString();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return UserName;
        }

        public void InsertOfContact(InsertOfContactUs InsertOfContactUsObj)
        {
            using (SqlConnection con = GetConnection())
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("InsertContactUs_SP", con);

                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Name", InsertOfContactUsObj.Name);
                    cmd.Parameters.AddWithValue("@Email", InsertOfContactUsObj.Email);
                    cmd.Parameters.AddWithValue("@Subject", InsertOfContactUsObj.Subject);
                    cmd.Parameters.AddWithValue("@Message", InsertOfContactUsObj.Message);



                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

            public void UpdateOfTrainer(UpdateOfTrainers UpdateOfTrainersobj)
            {
            using (SqlConnection con = GetConnection())
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("UpdateTrainer", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TrainerID", UpdateOfTrainersobj.TrainerID);
                    cmd.Parameters.AddWithValue("@Name", UpdateOfTrainersobj.Name);
                    cmd.Parameters.AddWithValue("@Bio", UpdateOfTrainersobj.Bio);
                    cmd.Parameters.AddWithValue("@Age", UpdateOfTrainersobj.Age);
                    cmd.Parameters.AddWithValue("@Experience", UpdateOfTrainersobj.Experience);
                    cmd.Parameters.AddWithValue("@ImagePath", UpdateOfTrainersobj.ImagePath);
                    cmd.Parameters.AddWithValue("@Email", UpdateOfTrainersobj.Email);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
                catch (Exception ex)
                {
                    throw ex;
                }

            }

        }


    }
}



