using MauiAppProjetoCerto.Models;
using SQLite;

namespace MauiAppProjetoCerto.Helpers
{
    public class SQLiteDatabaseHelper
    {
        readonly SQLiteAsyncConnection _conn;

        public SQLiteDatabaseHelper(string path)
        {
            _conn = new SQLiteAsyncConnection(path);
            _conn.CreateTableAsync<Usuario>().Wait();
            _conn.CreateTableAsync<Historico>().Wait();
        }

        public Task<int> InsertUsuario(Usuario u)
        {
            return _conn.InsertAsync(u);
        }

        public Task<Usuario> ValidarLogin(string email, string senha)
        {
            return _conn.Table<Usuario>()
                        .Where(u => u.Email == email && u.Senha == senha)
                        .FirstOrDefaultAsync();
        }

        public Task<int> InsertHistorico(Historico h)
        {
            return _conn.InsertAsync(h);
        }

        public Task<List<Historico>> GetAllHistorico()
        {
            return _conn.Table<Historico>()
                        .OrderByDescending(h => h.DataConsulta)
                        .ToListAsync();
        }

        public Task<List<Historico>> FiltrarHistorico(DateTime dataInicio, DateTime dataFim)
        {
            DateTime fimAjustado = new DateTime(dataFim.Year, dataFim.Month, dataFim.Day, 23, 59, 59);

            return _conn.Table<Historico>()
                        .Where(h => h.DataConsulta >= dataInicio && h.DataConsulta <= fimAjustado)
                        .OrderByDescending(h => h.DataConsulta)
                        .ToListAsync();
        }
    }
}