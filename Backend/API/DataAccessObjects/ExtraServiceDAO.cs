using BusinessObjects.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataAccessObjects
{
    public class ExtraServiceDAO
    {
        public static List<ExtraService> GetExtraServices()
        {
            try
            {
                using var context = new HotelDbContext();
                return context.ExtraServices.ToList();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static ExtraService GetExtraServiceById(string id)
        {
            try
            {
                using var context = new HotelDbContext();
                return context.ExtraServices.FirstOrDefault(es => es.EServiceID == id);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static void SaveExtraService(ExtraService extraService)
        {
            try
            {
                using var context = new HotelDbContext();
                context.ExtraServices.Add(extraService);
                context.SaveChanges();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static void UpdateExtraService(ExtraService extraService)
        {
            try
            {
                using var context = new HotelDbContext();
                var existingExtraService = context.ExtraServices.FirstOrDefault(es => es.EServiceID == extraService.EServiceID);
                if (existingExtraService != null)
                {
                    existingExtraService.ESName = extraService.ESName;
                    existingExtraService.ESType = extraService.ESType;
                    existingExtraService.Unit = extraService.Unit;
                    existingExtraService.PricePerUnit = extraService.PricePerUnit;
                    existingExtraService.Description = extraService.Description;
                    context.SaveChanges();
                }
                else
                {
                    throw new Exception($"ExtraService with ID '{extraService.EServiceID}' not found.");
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static void DeleteExtraService(ExtraService extraService)
        {
            try
            {
                using var context = new HotelDbContext();
                var existingExtraService = context.ExtraServices.FirstOrDefault(es => es.EServiceID == extraService.EServiceID);
                if (existingExtraService != null)
                {
                    context.ExtraServices.Remove(existingExtraService);
                    context.SaveChanges();
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }
    }
}