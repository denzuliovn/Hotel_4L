using BusinessObjects.Entities;
using DataAccessObjects;
using System.Collections.Generic;

namespace Repositories
{
    public class ManagerRepository : IManagerRepository
    {
        public List<Manager> GetManagers() => ManagerDAO.GetManagers();
        public Manager GetManagerById(string id) => ManagerDAO.GetManagerById(id);
        public void SaveManager(Manager manager) => ManagerDAO.SaveManager(manager);
        public void UpdateManager(Manager manager) => ManagerDAO.UpdateManager(manager);
        public void DeleteManager(Manager manager) => ManagerDAO.DeleteManager(manager);
    }
}