using System.Threading.Tasks;

namespace POS_System.Services;

public interface IDatabaseService
{
    Task InitializeDatabaseAsync();
    Task<bool> TestConnectionAsync();
    Task BackupDatabaseAsync(string backupPath);
    Task RestoreDatabaseAsync(string backupPath);
    Task<string> GetDatabasePathAsync();
}