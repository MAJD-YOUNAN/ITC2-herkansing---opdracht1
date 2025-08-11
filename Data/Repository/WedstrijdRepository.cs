using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using ITC2Wedstrijd.Models;
using ITC2Wedstrijd.Data.IRepository;

namespace ITC2Wedstrijd.Data.Repository;

public class WedstrijdRepository : BaseRepository, IWedstrijdRepository
{
    public IEnumerable<WedstrijdListItem> GetAllForList()
    {
        using var con = new SqlConnection(ConnectionString);
        const string sql = @"
            SELECT  w.id            AS Id,
                    w.datum         AS Datum,
                    tp.Naam         AS Thuis,
                    up.Naam         AS Uit,
                    w.uitslagploeg1 AS ThuisScore,
                    w.uitslagploeg2 AS UitScore
            FROM Wedstrijd w
            JOIN Ploeg tp ON tp.Id = w.ploeg1id
            JOIN Ploeg up ON up.Id = w.ploeg2id
            ORDER BY w.datum DESC;";
        return con.Query<WedstrijdListItem>(sql);
    }

    public IEnumerable<Wedstrijd> GetAll()
    {
        using var con = new SqlConnection(ConnectionString);
        const string sql = @"
            SELECT  id              AS Id,
                    datum           AS Datum,
                    ploeg1id        AS ThuisPloegId,
                    ploeg2id        AS UitPloegId,
                    uitslagploeg1   AS ThuisPloegScore,
                    uitslagploeg2   AS UitPloegScore
            FROM Wedstrijd
            ORDER BY datum DESC;";
        return con.Query<Wedstrijd>(sql);
    }

    public Wedstrijd? GetById(int id)
    {
        using var con = new SqlConnection(ConnectionString);
        const string sql = @"
            SELECT  id              AS Id,
                    datum           AS Datum,
                    ploeg1id        AS ThuisPloegId,
                    ploeg2id        AS UitPloegId,
                    uitslagploeg1   AS ThuisPloegScore,
                    uitslagploeg2   AS UitPloegScore
            FROM Wedstrijd
            WHERE id = @id;";
        return con.QuerySingleOrDefault<Wedstrijd>(sql, new { id });
    }

    public int Insert(Wedstrijd w)
    {
        using var con = new SqlConnection(ConnectionString);
        const string sql = @"
            INSERT INTO Wedstrijd (datum, ploeg1id, ploeg2id, uitslagploeg1, uitslagploeg2)
            VALUES (@Datum, @ThuisPloegId, @UitPloegId, @ThuisPloegScore, @UitPloegScore);
            SELECT CAST(SCOPE_IDENTITY() AS int);";
        return con.ExecuteScalar<int>(sql, w);
    }

    public int Update(Wedstrijd w)
    {
        using var con = new SqlConnection(ConnectionString);
        const string sql = @"
            UPDATE Wedstrijd
               SET datum         = @Datum,
                   ploeg1id      = @ThuisPloegId,
                   ploeg2id      = @UitPloegId,
                   uitslagploeg1 = @ThuisPloegScore,
                   uitslagploeg2 = @UitPloegScore
             WHERE id = @Id;";
        return con.Execute(sql, w);
    }

    public int Delete(int id)
    {
        using var con = new SqlConnection(ConnectionString);
        const string sql = "DELETE FROM Wedstrijd WHERE id = @id;";
        return con.Execute(sql, new { id });
    }

    
    public IEnumerable<PloegStat> GetPloegStats()
    {
        const string sql = @"
            SELECT  p.id       AS PloegId,
                    p.naam     AS PloegNaam,
                    SUM(CASE WHEN w.id IS NULL THEN 0 ELSE 1 END) AS Gespeeld,
                    SUM(CASE 
                            WHEN (w.ploeg1id = p.id AND w.uitslagploeg1 > w.uitslagploeg2) OR
                                 (w.ploeg2id = p.id AND w.uitslagploeg2 > w.uitslagploeg1)
                            THEN 1 ELSE 0 END) AS Gewonnen,
                    SUM(CASE 
                            WHEN w.uitslagploeg1 = w.uitslagploeg2 AND (w.ploeg1id = p.id OR w.ploeg2id = p.id)
                            THEN 1 ELSE 0 END) AS Gelijk,
                    SUM(CASE 
                            WHEN (w.ploeg1id = p.id AND w.uitslagploeg1 < w.uitslagploeg2) OR
                                 (w.ploeg2id = p.id AND w.uitslagploeg2 < w.uitslagploeg1)
                            THEN 1 ELSE 0 END) AS Verloren
            FROM Ploeg p
            LEFT JOIN Wedstrijd w
                   ON w.ploeg1id = p.id OR w.ploeg2id = p.id
            GROUP BY p.id, p.naam
            ORDER BY p.naam;";

        using IDbConnection db = new SqlConnection(ConnectionString);
        return db.Query<PloegStat>(sql);
    }

    
    public PloegStat GetPloegResult(int ploegId)
    {
        const string sql = @"
            SELECT  p.id       AS PloegId,
                    p.naam     AS PloegNaam,
                    SUM(CASE WHEN w.id IS NULL THEN 0 ELSE 1 END) AS Gespeeld,
                    SUM(CASE 
                            WHEN (w.ploeg1id = p.id AND w.uitslagploeg1 > w.uitslagploeg2) OR
                                 (w.ploeg2id = p.id AND w.uitslagploeg2 > w.uitslagploeg1)
                            THEN 1 ELSE 0 END) AS Gewonnen,
                    SUM(CASE 
                            WHEN w.uitslagploeg1 = w.uitslagploeg2 AND (w.ploeg1id = p.id OR w.ploeg2id = p.id)
                            THEN 1 ELSE 0 END) AS Gelijk,
                    SUM(CASE 
                            WHEN (w.ploeg1id = p.id AND w.uitslagploeg1 < w.uitslagploeg2) OR
                                 (w.ploeg2id = p.id AND w.uitslagploeg2 < w.uitslagploeg1)
                            THEN 1 ELSE 0 END) AS Verloren
            FROM Ploeg p
            LEFT JOIN Wedstrijd w
                   ON w.ploeg1id = p.id OR w.ploeg2id = p.id
            WHERE p.id = @ploegId
            GROUP BY p.id, p.naam;";

        using var con = new SqlConnection(ConnectionString);
        
        var result = con.QuerySingleOrDefault<PloegStat>(sql, new { ploegId })
                     ?? new PloegStat { PloegId = ploegId, PloegNaam = "", Gespeeld = 0, Gewonnen = 0, Gelijk = 0, Verloren = 0 };

        return result;
    }
}
