public class Database
    {
        public static string connectionString = @Data Source=(LocalDB)MSSQLLocalDB;AttachDbFilename=DataDirectoryDatabase1.mdf;Integrated Security=True;

        public static DataTable GetDataTable(string sql)
        {
            var conn = new SqlConnection(connectionString);
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand(sql, conn);
            SqlDataAdapter da = new SqlDataAdapter(cmd);

            da.Fill(dt);

            conn.Close();
            return dt;
        }

        public static int Exec(string sql)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }