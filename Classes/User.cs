using System;
using MySql.Data.MySqlClient;

namespace Calendar_TeamProject.Classes
{
    public abstract class User
    {
        public int userID { get; protected set; }
        public string name { get; protected set; }
        public string email { get; protected set; }
        public string role { get; protected set; }

        // checks the username and password in the database and loads this user's information
        public virtual bool login(string username, string password)
        {
            using (MySqlConnection con = new MySqlConnection(Calendar.ConnectionString))
            {
                con.Open();
                MySqlCommand cmd = new MySqlCommand("SELECT user_id, name, email, role FROM ELI_EAIN_users WHERE username = @user AND password_hash = SHA2(@pass, 256)", con);
                cmd.Parameters.AddWithValue("@user", username);
                cmd.Parameters.AddWithValue("@pass", password);
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return false;
                    }
                    userID = Convert.ToInt32(reader["user_id"]);
                    name = (string)reader["name"];
                    email = (string)reader["email"];
                    role = (string)reader["role"];
                    return true;
                }
            }
        }

        // clears the session data from memory
        public virtual void logOut()
        {
            userID = 0;
            name = null;
            email = null;
            role = null;
        }
    }
}
