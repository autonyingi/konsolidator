using Konsolidator.Core.Models;
using Microsoft.Data.Sqlite;

namespace Konsolidator.Core.Services;

public class DataService : IDataService {
  private readonly string _connectionString;

  public DataService(string connectionString) {
    _connectionString = connectionString;
  }

  public void InitializeDatabase() {
    using var connection = new SqliteConnection(_connectionString);
    connection.Open();

    var command = connection.CreateCommand();
    command.CommandText = @"
      CREATE TABLE IF NOT EXISTS Jobs (
        Id INTEGER PRIMARY KEY AUTOINCREMENT,
        SourceFile TEXT NOT NULL,
        Status TEXT NOT NULL,
        TotalRecords INTEGER NOT NULL,
        CreatedAt TEXT NOT NULL
      );
    ";
    command.ExecuteNonQuery();
  }

  public int CreateJob(string sourceFile) {
    using var connection = new SqliteConnection(_connectionString);
    connection.Open();

    var command = connection.CreateCommand();
    command.CommandText = @"
      INSERT INTO Jobs (SourceFile, Status, TotalRecords, CreatedAt)
      VALUES ($sourceFile, 'New', 0, $createdAt);
      SELECT last_insert_rowid();
    ";
    command.Parameters.AddWithValue("$sourceFile", sourceFile);
    command.Parameters.AddWithValue("$createdAt", DateTime.UtcNow.ToString("O"));

    return Convert.ToInt32(command.ExecuteScalar());
  }

  public void UpdateJobStatus(int jobId, string status, int totalRecords) {
    using var connection = new SqliteConnection(_connectionString);
    connection.Open();

    var command = connection.CreateCommand();
    command.CommandText = @"
      UPDATE Jobs
      SET Status = $status, TotalRecords = $totalRecords
      WHERE Id = $id;
    ";
    command.Parameters.AddWithValue("$status", status);
    command.Parameters.AddWithValue("$totalRecords", totalRecords);
    command.Parameters.AddWithValue("$id", jobId);

    command.ExecuteNonQuery();
  }

  public IEnumerable<MigrationJob> GetJobs() {
    using var connection = new SqliteConnection(_connectionString);
    connection.Open();

    var command = connection.CreateCommand();
    command.CommandText = "SELECT Id, SourceFile, Status, TotalRecords, CreatedAt FROM Jobs ORDER BY CreatedAt DESC;";

    using var reader = command.ExecuteReader();
    while (reader.Read()) {
      yield return new MigrationJob {
        Id = reader.GetInt32(0),
        SourceFile = reader.GetString(1),
        Status = reader.GetString(2),
        TotalRecords = reader.GetInt32(3),
        CreatedAt = DateTime.Parse(reader.GetString(4))
      };
    }
  }
}
