using ArtGalleryMVC.Models;
using Microsoft.Data.SqlClient;

namespace ArtGalleryMVC.Data
{
    public class ArtworkRepository : IArtworkRepository
    {
        private readonly string _connectionString;

        public ArtworkRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        public List<Artwork> GetAll()
        {
            var list = new List<Artwork>();
            using SqlConnection con = new SqlConnection(_connectionString);
            con.Open();

            using SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.Artworks ORDER BY Id DESC", con);
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(MapReader(reader));
            }
            return list;
        }

        public Artwork? GetById(int id)
        {
            using SqlConnection con = new SqlConnection(_connectionString);
            con.Open();

            using SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.Artworks WHERE Id = @Id", con);
            cmd.Parameters.AddWithValue("@Id", id);

            using SqlDataReader reader = cmd.ExecuteReader();
            return reader.Read() ? MapReader(reader) : null;
        }

        public void Add(Artwork artwork)
        {
            using SqlConnection con = new SqlConnection(_connectionString);
            con.Open();

            string query = @"
                INSERT INTO dbo.Artworks (Title, ArtistName, Medium, Price, Status, ImagePath)
                VALUES (@Title, @ArtistName, @Medium, @Price, @Status, @ImagePath)";

            using SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Title", artwork.Title);
            cmd.Parameters.AddWithValue("@ArtistName", artwork.ArtistName);
            cmd.Parameters.AddWithValue("@Medium", artwork.Medium);
            cmd.Parameters.AddWithValue("@Price", artwork.Price);
            cmd.Parameters.AddWithValue("@Status", artwork.Status);
            cmd.Parameters.AddWithValue("@ImagePath", (object?)artwork.ImagePath ?? DBNull.Value);
            cmd.ExecuteNonQuery();
        }

        public bool Update(Artwork artwork)
        {
            using SqlConnection con = new SqlConnection(_connectionString);
            con.Open();

            string query = @"
                UPDATE dbo.Artworks SET
                    Title = @Title,
                    ArtistName = @ArtistName,
                    Medium = @Medium,
                    Price = @Price,
                    Status = @Status,
                    ImagePath = @ImagePath
                WHERE Id = @Id";

            using SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Id", artwork.Id);
            cmd.Parameters.AddWithValue("@Title", artwork.Title);
            cmd.Parameters.AddWithValue("@ArtistName", artwork.ArtistName);
            cmd.Parameters.AddWithValue("@Medium", artwork.Medium);
            cmd.Parameters.AddWithValue("@Price", artwork.Price);
            cmd.Parameters.AddWithValue("@Status", artwork.Status);
            cmd.Parameters.AddWithValue("@ImagePath", (object?)artwork.ImagePath ?? DBNull.Value);

            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Delete(int id)
        {
            using SqlConnection con = new SqlConnection(_connectionString);
            con.Open();

            using SqlCommand cmd = new SqlCommand("DELETE FROM dbo.Artworks WHERE Id = @Id", con);
            cmd.Parameters.AddWithValue("@Id", id);
            return cmd.ExecuteNonQuery() > 0;
        }

        private static Artwork MapReader(SqlDataReader reader)
        {
            return new Artwork
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                Title = reader["Title"] as string ?? string.Empty,
                ArtistName = reader["ArtistName"] as string ?? string.Empty,
                Medium = reader["Medium"] as string ?? string.Empty,
                Price = (decimal)reader["Price"],
                Status = reader["Status"] as string ?? "AVAILABLE",
                ImagePath = reader["ImagePath"] as string
            };
        }
    }
}
