using BusinessObjects.Entities;
using System.Collections.Generic;

namespace Repositories
{
    public interface IManagerRepository
    {
        List<Manager> GetManagers();
        Manager GetManagerById(string id);
        void SaveManager(Manager manager);
        void UpdateManager(Manager manager);
        void DeleteManager(Manager manager);
    }
}