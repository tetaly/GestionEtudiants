using GestionEtudiants.Models;
using SQLite;

namespace GestionEtudiants.Services;

public class EtudiantDatabase
{
    private SQLiteAsyncConnection? _database;
    private async Task InitAsync()
    {
        if (_database is not null) return;
        _database = new SQLiteAsyncConnection(Path.Combine(FileSystem.AppDataDirectory, "etudiants.db3"));
        await _database.CreateTableAsync<Etudiant>();
    }
    public async Task<List<Etudiant>> GetAllAsync() { await InitAsync(); return await _database!.Table<Etudiant>().OrderBy(e => e.Nom).ToListAsync(); }
    public async Task<int> SaveAsync(Etudiant e) { await InitAsync(); return e.Matricule == 0 ? await _database!.InsertAsync(e) : await _database!.UpdateAsync(e); }
    public async Task<int> DeleteAsync(Etudiant e) { await InitAsync(); return await _database!.DeleteAsync(e); }
}
