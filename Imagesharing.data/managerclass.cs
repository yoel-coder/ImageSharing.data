using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Imagesharing.data
{
    public class Image
    {
        int id {  get; set; }
        public string Password { get; set; }
        public string Path { get; set; }
        public int Views { get; set; }



    }
    public class Managerclass
    {
        private readonly string _connectionstring;
        public Managerclass(string connectionString)
        {
            _connectionstring = connectionString;
        }

        public int Addimage(string password,string path)
        {
            using var connection = new SqlConnection(_connectionstring);
            using var cmd = connection.CreateCommand();
            cmd.CommandText = "insert into privateimages (password,imagePath,views)values(@password,@path,@views)select scope_IDENTITY()";
            cmd.Parameters.AddWithValue("@Password",password);
            cmd.Parameters.AddWithValue("@path", path);
            cmd.Parameters.AddWithValue("@views", 0);
            connection.Open();
         
            int id = (int)(decimal)cmd.ExecuteScalar();
            return id;
        }
        public Image GetImage(int id)
        {

            using var connection = new SqlConnection(_connectionstring);
            using var cmd = connection.CreateCommand();
         
            cmd.CommandText = "select * from privateimages where id=@id";
            cmd.Parameters.AddWithValue("@id", id);
            connection.Open();
            var reader = cmd.ExecuteReader();
            reader.Read();
            var image = new Image();
             image.Path =(string)reader["imagepath"];
            image.Views = (int)reader["views"];
            return image;
        }

        public string GetPassword(int id)
        {

            using var connection = new SqlConnection(_connectionstring);
            using var cmd = connection.CreateCommand();
            cmd.CommandText = "select Password from privateimages where id = @id";
            cmd.Parameters.AddWithValue("@id",id);
            connection.Open();
            var reader = cmd.ExecuteReader();
            reader.Read();
             var password = (string)reader["Password"];
            return password;

        }

        public void IncreseViews(int id)
        {

            {
                using var connection = new SqlConnection(_connectionstring);
                using var cmd = connection.CreateCommand();
                cmd.CommandText = "update PrivateImages set views = views + 1 where id=@id";
                cmd.Parameters.AddWithValue("@id", id);
                connection.Open();
                cmd.ExecuteNonQuery();




            }


        }

    }
}
