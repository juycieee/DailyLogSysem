using Microsoft.Extensions.Options;
using MongoDB.Driver;
using DailyLogSystem.Models;

namespace DailyLogSystem.Services
{
    public class MongoDbSettings
    {
        public string ConnectionString { get; set; } = "";
        public string DatabaseName { get; set; } = "";
        public string CollectionName { get; set; } = "Employees";
    }

    public class MongoDbService
    {
        private readonly IMongoCollection<Employee> _employees;

        public MongoDbService(IOptions<MongoDbSettings> options)
        {
            var settings = options.Value;
            var client = new MongoClient(settings.ConnectionString);
            var database = client.GetDatabase(settings.DatabaseName);
            _employees = database.GetCollection<Employee>(settings.CollectionName);
        }

        public async Task CreateEmployeeAsync(Employee emp) =>
            await _employees.InsertOneAsync(emp);

        public async Task<Employee?> GetByEmailAsync(string email) =>
            await _employees.Find(e => e.Email == email).FirstOrDefaultAsync();

        public async Task<Employee?> GetByEmployeeIdAsync(string id) =>
            await _employees.Find(e => e.EmployeeId == id).FirstOrDefaultAsync();
    }
}
