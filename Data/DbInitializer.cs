using Microsoft.Data.SqlClient;

namespace ArtGalleryMVC.Data
{
    public static class DbInitializer
    {
        public static void EnsureDatabaseCreated(IConfiguration configuration)
        {
            string targetCs = configuration.GetConnectionString("DefaultConnection")!;
            var builder = new SqlConnectionStringBuilder(targetCs) { InitialCatalog = "master" };

            using (SqlConnection masterCon = new SqlConnection(builder.ConnectionString))
            {
                masterCon.Open();
                using SqlCommand cmd = new SqlCommand(
                    "IF DB_ID('Lab09ArtGalleryDB') IS NULL CREATE DATABASE Lab09ArtGalleryDB;", masterCon);
                cmd.ExecuteNonQuery();
            }

            using (SqlConnection con = new SqlConnection(targetCs))
            {
                con.Open();
                string createSql = @"
                    IF OBJECT_ID('dbo.Artworks', 'U') IS NULL
                    BEGIN
                        CREATE TABLE [dbo].[Artworks]
                        (
                            [Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
                            [Title] NVARCHAR(100) NOT NULL,
                            [ArtistName] NVARCHAR(100) NOT NULL,
                            [Medium] NVARCHAR(50) NOT NULL,
                            [Price] DECIMAL(10, 2) NOT NULL,
                            [Status] NVARCHAR(30) NOT NULL,
                            [ImagePath] NVARCHAR(260) NULL
                        );
                    END";
                using (SqlCommand tblCmd = new SqlCommand(createSql, con))
                {
                    tblCmd.ExecuteNonQuery();
                }

                using (SqlCommand countCmd = new SqlCommand("SELECT COUNT(*) FROM dbo.Artworks", con))
                {
                    if ((int)countCmd.ExecuteScalar()! == 0)
                    {
                        string seedSql = @"
                            INSERT INTO dbo.Artworks (Title, ArtistName, Medium, Price, Status, ImagePath)
                            VALUES
                            ('Midnight Calligraphic Reverie', 'Sadequain Naqvi', 'Oil on Canvas', 850.00, 'AVAILABLE', '/images/artworks/midnight_reverie.png'),
                            ('Monsoon Horizon', 'Zainab Vance', 'Acrylic', 420.00, 'AVAILABLE', '/images/artworks/monsoon_horizon.png'),
                            ('Indus Twilight', 'Anna Molka', 'Oil on Canvas', 610.00, 'RESERVED', '/images/artworks/indus_twilight.png'),
                            ('Walled City Heritage', 'A.R. Chughtai', 'Watercolor', 340.00, 'SOLD', '/images/artworks/walled_city.png');";
                        using SqlCommand seedCmd = new SqlCommand(seedSql, con);
                        seedCmd.ExecuteNonQuery();
                    }
                }
            }
        }
    }
}
