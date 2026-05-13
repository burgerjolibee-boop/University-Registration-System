
using University_Registration_System.Repository;

namespace University_Registration_System.Repository
{
    public static class AppData
    {
        // Single shared in-memory repository for the application
        public static University_Registration_System.Repository.InMemoryRepository Repo { get; } = new InMemoryRepository();
    }
}