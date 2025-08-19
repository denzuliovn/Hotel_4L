using BusinessObjects.Entities;
using System.Collections.Generic;

namespace Services
{
    public interface IManagerService
    {
        List<Manager> GetManagers();
        Manager GetManagerById(string id);
        void SaveManager(Manager manager);
        void UpdateManager(Manager manager);
        void DeleteManager(Manager manager);
    }
}