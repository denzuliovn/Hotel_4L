using BusinessObjects.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataAccessObjects
{
    public class ServicesDAO
    {
        public static List<BusinessObjects.Entities.Services> GetServices()
        {
            try
            {
                using var context = new HotelDbContext();
                return context.Services.Include(s => s.RoomType).ToList();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static BusinessObjects.Entities.Services GetServiceById(string rTypeId, string serviceName)
        {
            try
            {
                using var context = new HotelDbContext();
                return context.Services.Include(s => s.RoomType)
                    .FirstOrDefault(s => s.RTypeID == rTypeId && s.ServiceName == serviceName);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static void SaveService(BusinessObjects.Entities.Services service)
        {
            try
            {
                using var context = new HotelDbContext();
                var roomType = context.RoomTypes.Find(service.RTypeID);
                if (roomType == null)
                {
                    throw new Exception($"RoomType with ID '{service.RTypeID}' not found.");
                }
                service.RoomType = roomType;
                context.Services.Add(service);
                context.SaveChanges();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static void UpdateService(BusinessObjects.Entities.Services service)
        {
            try
            {
                using var context = new HotelDbContext();
                var existingService = context.Services.FirstOrDefault(s => s.RTypeID == service.RTypeID && s.ServiceName == service.ServiceName);
                if (existingService != null)
                {
                    if (existingService.RTypeID != service.RTypeID)
                    {
                        var roomType = context.RoomTypes.Find(service.RTypeID);
                        if (roomType == null)
                        {
                            throw new Exception($"RoomType with ID '{service.RTypeID}' not found.");
                        }
                        existingService.RTypeID = service.RTypeID;
                        existingService.RoomType = roomType;
                    }
                    context.SaveChanges();
                }
                else
                {
                    throw new Exception($"Service with RTypeID '{service.RTypeID}' and ServiceName '{service.ServiceName}' not found.");
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static void DeleteService(BusinessObjects.Entities.Services service)
        {
            try
            {
                using var context = new HotelDbContext();
                var existingService = context.Services.FirstOrDefault(s => s.RTypeID == service.RTypeID && s.ServiceName == service.ServiceName);
                if (existingService != null)
                {
                    context.Services.Remove(existingService);
                    context.SaveChanges();
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static List<BusinessObjects.Entities.Services> GetServicesByRoomType(string rTypeId)
        {
            try
            {
                using var context = new HotelDbContext();
                return context.Services
                    .Include(s => s.RoomType)
                    .Where(s => s.RTypeID == rTypeId)
                    .ToList();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }
    }
}