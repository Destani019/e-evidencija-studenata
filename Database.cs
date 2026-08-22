using System;
using System.Data;
using System.Data.SQLite;
using System.IO;

public static class Database
{
    private static string dbPath = "evidencija.db";
    private static string connectionString = $"Data Source={dbPath};Version=3;";

    static Database()
    {
        if (!File.Exists(dbPath))
        {
            SQLiteConnection.CreateFile(dbPath);
            KreirajTabele();
        }
    }
    private static void KreirajTabele()
    {
        using (var conn = new SQLiteConnection(connectionString))
        {
            conn.Open();
            var cmd = conn.CreateCommand();

            cmd.CommandText = @"
                CREATE TABLE Studenti (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Ime TEXT,
                    Prezime TEXT,
                    Indeks TEXT
                );
                CREATE TABLE Predmeti (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Naziv TEXT,
                    Profesor TEXT,
                    Godina INTEGER
                );
                CREATE TABLE Prisustva (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    StudentId INTEGER,
                    PredmetId INTEGER,
                    Datum TEXT,
                    Prisutan INTEGER
                );
                CREATE TABLE Rokovi (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Naziv TEXT,
                    Datum TEXT
                );
                CREATE TABLE Prijave (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    StudentId INTEGER,
                    PredmetId INTEGER,
                    RokId INTEGER
                );
            ";
            cmd.ExecuteNonQuery();
        }
    }
    public static void DodajStudenta(string ime, string prezime, string indeks)
    {
        using (var conn = new SQLiteConnection(connectionString))
        {
            conn.Open();
            var cmd = new SQLiteCommand("INSERT INTO Studenti (Ime, Prezime, Indeks) VALUES (@ime, @prezime, @indeks)", conn);
            cmd.Parameters.AddWithValue("@ime", ime);
            cmd.Parameters.AddWithValue("@prezime", prezime);
            cmd.Parameters.AddWithValue("@indeks", indeks);
            cmd.ExecuteNonQuery();
        }
    }

    public static DataTable UcitajStudente()
    {
        using (var conn = new SQLiteConnection(connectionString))
        {
            conn.Open();
            var da = new SQLiteDataAdapter("SELECT * FROM Studenti", conn);
            var dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
    }
    public static void DodajPredmet(string naziv, string profesor, int godina)
    {
        using (var conn = new SQLiteConnection(connectionString))
        {
            conn.Open();
            var cmd = new SQLiteCommand("INSERT INTO Predmeti (Naziv, Profesor, Godina) VALUES (@naziv, @profesor, @godina)", conn);
            cmd.Parameters.AddWithValue("@naziv", naziv);
            cmd.Parameters.AddWithValue("@profesor", profesor);
            cmd.Parameters.AddWithValue("@godina", godina);
            cmd.ExecuteNonQuery();
        }
    }

    public static DataTable UcitajPredmete()
    {
        using (var conn = new SQLiteConnection(connectionString))
        {
            conn.Open();
            var da = new SQLiteDataAdapter("SELECT * FROM Predmeti", conn);
            var dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
    }

    public static void DodajPrisustvo(int studentId, int predmetId, string datum, bool prisutan)
    {
        using (var conn = new SQLiteConnection(connectionString))
        {
            conn.Open();
            var cmd = new SQLiteCommand("INSERT INTO Prisustva (StudentId, PredmetId, Datum, Prisutan) VALUES (@s, @p, @d, @pris)", conn);
            cmd.Parameters.AddWithValue("@s", studentId);
            cmd.Parameters.AddWithValue("@p", predmetId);
            cmd.Parameters.AddWithValue("@d", datum);
            cmd.Parameters.AddWithValue("@pris", prisutan ? 1 : 0);
            cmd.ExecuteNonQuery();
        }
    }
    public static DataTable UcitajPrisustva()
    {
        using (var conn = new SQLiteConnection(connectionString))
        {
            conn.Open();
            var da = new SQLiteDataAdapter(@"
            SELECT st.Ime || ' ' || st.Prezime AS Student, pr.Naziv AS Predmet, Datum
            FROM Prisustva
            JOIN Studenti st ON st.Id = Prisustva.StudentId
            JOIN Predmeti pr ON pr.Id = Prisustva.PredmetId", conn);
            var dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
    }
    public static void DodajRok(string naziv, string datum)
    {
        using (var conn = new SQLiteConnection(connectionString))
        {
            conn.Open();
            var cmd = new SQLiteCommand("INSERT INTO Rokovi (Naziv, Datum) VALUES (@naziv, @datum)", conn);
            cmd.Parameters.AddWithValue("@naziv", naziv);
            cmd.Parameters.AddWithValue("@datum", datum);
            cmd.ExecuteNonQuery();
        }
    }
    public static DataTable UcitajRokove()
    {
        using (var conn = new SQLiteConnection(connectionString))
        {
            conn.Open();
            var da = new SQLiteDataAdapter("SELECT * FROM Rokovi", conn);
            var dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
    }
    public static void DodajPrijavu(int studentId, int predmetId, int rokId)
    {
        using (var conn = new SQLiteConnection(connectionString))
        {
            conn.Open();
            var cmd = new SQLiteCommand("INSERT INTO Prijave (StudentId, PredmetId, RokId) VALUES (@s, @p, @r)", conn);
            cmd.Parameters.AddWithValue("@s", studentId);
            cmd.Parameters.AddWithValue("@p", predmetId);
            cmd.Parameters.AddWithValue("@r", rokId);
            cmd.ExecuteNonQuery();
        }
    }
    public static DataTable UcitajPrijave()
    {
        using (var conn = new SQLiteConnection(connectionString))
        {
            conn.Open();
            var da = new SQLiteDataAdapter(@"
            SELECT st.Ime || ' ' || st.Prezime AS Student, pr.Naziv AS Predmet, rk.Naziv AS Rok
            FROM Prijave
            JOIN Studenti st ON st.Id = Prijave.StudentId
            JOIN Predmeti pr ON pr.Id = Prijave.PredmetId
            JOIN Rokovi rk ON rk.Id = Prijave.RokId", conn);
            var dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
    }
    public static DataTable BrojPrijavaPoStudentu()
    {
        using (var conn = new SQLiteConnection(connectionString))
        {
            conn.Open();
            var da = new SQLiteDataAdapter(@"
            SELECT st.Ime || ' ' || st.Prezime AS Student, COUNT(*) AS BrojPrijava
            FROM Prijave
            JOIN Studenti st ON st.Id = Prijave.StudentId
            GROUP BY Student", conn);
            var dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
    }
}
