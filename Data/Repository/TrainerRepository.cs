using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using ITC2Wedstrijd.Models;
using ITC2Wedstrijd.Data.IRepository;

namespace ITC2Wedstrijd.Data.Repository
{
    public class TrainerRepository : BaseRepository, ITrainerRepository
    {
        public IEnumerable<Trainer> GetAll()
        {
            using IDbConnection db = new SqlConnection(ConnectionString);
            const string sql = @"SELECT Id, Voornaam, Naam FROM Trainer ORDER BY Naam, Voornaam;";
            return db.Query<Trainer>(sql);
        }

        public IEnumerable<Trainer> GetByPloeg(int ploegId)
        {
            using IDbConnection db = new SqlConnection(ConnectionString);
            const string sql = @"
                SELECT t.Id, t.Voornaam, t.Naam
                FROM Trainer t
                JOIN TrainerPloeg tp ON tp.TrainerId = t.Id
                WHERE tp.PloegId = @ploegId
                ORDER BY t.Naam, t.Voornaam;";
            return db.Query<Trainer>(sql, new { ploegId });
        }

        public IEnumerable<Trainer> GetAvailableForPloeg(int ploegId)
        {
            using IDbConnection db = new SqlConnection(ConnectionString);
            const string sql = @"
                SELECT t.Id, t.Voornaam, t.Naam
                FROM Trainer t
                WHERE NOT EXISTS (
                    SELECT 1 FROM TrainerPloeg tp
                    WHERE tp.TrainerId = t.Id AND tp.PloegId = @ploegId
                )
                ORDER BY t.Naam, t.Voornaam;";
            return db.Query<Trainer>(sql, new { ploegId });
        }

        public int AddToPloeg(int ploegId, int trainerId)
        {
            using IDbConnection db = new SqlConnection(ConnectionString);
            const string sql = @"
                IF NOT EXISTS (SELECT 1 FROM TrainerPloeg WHERE PloegId = @ploegId AND TrainerId = @trainerId)
                    INSERT TrainerPloeg(PloegId, TrainerId) VALUES(@ploegId, @trainerId);";
            return db.Execute(sql, new { ploegId, trainerId });
        }

        public int RemoveFromPloeg(int ploegId, int trainerId)
        {
            using IDbConnection db = new SqlConnection(ConnectionString);
            const string sql = @"DELETE FROM TrainerPloeg WHERE PloegId = @ploegId AND TrainerId = @trainerId;";
            return db.Execute(sql, new { ploegId, trainerId });
        }
    }
}

