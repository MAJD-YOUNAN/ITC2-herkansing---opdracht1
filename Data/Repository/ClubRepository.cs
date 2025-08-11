

namespace ITC2Wedstrijd.Data
{
    public class ClubRepository : BaseRepository, IClubRepository
    {
        public IEnumerable<Club> ClubOphalen()
        {
            string sql = @"SELECT * FROM Club Order By naam";
            using (IDbConnection db = new SqlConnection(ConnectionString))
            {
                var Club = db.Query<Club>(sql).ToList();
                return Club;
            }
        }

        public bool ToevoegenClub(Club club)
        {
               string sql = @"INSERT INTO Club (naam) VALUES ('" + club.Naam + "')";

               using IDbConnection db = new SqlConnection(ConnectionString);
               var affectedRows = db.Execute(sql);

               return affectedRows == 1;
            }

        public bool VerwijderenClub(int id)
        {
                string sql = @"DELETE FROM Club WHERE id = @id";

                 using IDbConnection db = new SqlConnection(ConnectionString);
                 var affectedRows = db.Execute(sql, new { id });

                 return affectedRows == 1;
        }

        public bool WijzigenClub(Club club)
        {
               string sql = @"UPDATE Club
                              SET naam = '" + club.Naam + "' WHERE id = " + @club.Id;

               using IDbConnection db = new SqlConnection(ConnectionString);
               var affectedRows = db.Execute(sql);

               return affectedRows == 1;

        }

        public IEnumerable<ClubPloegItem> GetClubsMetPloegen()
        {
            using var db = new SqlConnection(ConnectionString);
            const string sql = @"
                SELECT  c.Id   AS ClubId,
                        c.Naam AS ClubNaam,
                        p.Id   AS PloegId,
                        p.Naam AS PloegNaam
                FROM Club c
                LEFT JOIN Ploeg p ON p.ClubId = c.Id
                ORDER BY c.Naam, p.Naam;";
            return db.Query<ClubPloegItem>(sql);
        }
    }
}