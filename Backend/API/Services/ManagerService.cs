using BusinessObjects.Entities;
using Repositories;
using System.Collections.Generic;

namespace Services
{
    public class ManagerService : IManagerService
    {
        private readonly IManagerRepository _managerRepository;

        public ManagerService(IManagerRepository managerRepository)
        {
            _managerRepository = managerRepository;
        }

        public List<Manager> GetManagers() => _managerRepository.GetManagers();
        public Manager GetManagerById(string id) => _managerRepository.GetManagerById(id);
        public void SaveManager(Manager manager) => _managerRepository.SaveManager(manager);
        public void UpdateManager(Manager manager) => _managerRepository.UpdateManager(manager);
        public void DeleteManager(Manager manager) => _managerRepository.DeleteManager(manager);
    }
}