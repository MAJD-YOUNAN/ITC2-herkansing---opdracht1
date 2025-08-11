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
}
