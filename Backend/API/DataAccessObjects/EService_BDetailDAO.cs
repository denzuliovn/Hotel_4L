using BusinessObjects.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

namespace DataAccessObjects
{
    public class EServiceBDetailDAO
    {
        public static List<EService_BDetail> GetEServiceBDetails()
        {
            try
            {
                using var db = new HotelDbContext();
                return db.EService_BDetails
                    .Include(esbd => esbd.BookingDetail)
                    .Include(esbd => esbd.ExtraService)
                    .ToList();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static EService_BDetail GetEServiceBDetailById(string detailId, string eServiceId)
        {
            try
            {
                using var db = new HotelDbContext();
                return db.EService_BDetails
                    .Include(esbd => esbd.BookingDetail)
                    .Include(esbd => esbd.ExtraService)
                    .FirstOrDefault(esbd => esbd.DetailID == detailId && esbd.EServiceID == eServiceId);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static void SaveEServiceBDetail(EService_BDetail eServiceBDetail)
        {
            try
            {
                using var context = new HotelDbContext();
                var existingBookingDetail = context.BookingDetails.Find(eServiceBDetail.DetailID);
                if (existingBookingDetail == null)
                {
                    throw new Exception("Invalid DetailID.");
                }
                var existingExtraService = context.ExtraServices.Find(eServiceBDetail.EServiceID);
                if (existingExtraService == null)
                {
                    throw new Exception("Invalid EServiceID.");
                }
                eServiceBDetail.BookingDetail = existingBookingDetail;
                eServiceBDetail.ExtraService = existingExtraService;
                context.EService_BDetails.Add(eServiceBDetail);
                context.SaveChanges();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static void UpdateEServiceBDetail(EService_BDetail eServiceBDetail)
        {
            try
            {
                using var context = new HotelDbContext();
                var existingEServiceBDetail = context.EService_BDetails
                    .Include(esbd => esbd.BookingDetail)
                    .Include(esbd => esbd.ExtraService)
                    .FirstOrDefault(esbd => esbd.DetailID == eServiceBDetail.DetailID && esbd.EServiceID == eServiceBDetail.EServiceID);

                if (existingEServiceBDetail == null)
                {
                    throw new Exception($"EService_BDetail with DetailID '{eServiceBDetail.DetailID}' and EServiceID '{eServiceBDetail.EServiceID}' not found.");
                }

                // Update Quantity
                existingEServiceBDetail.Quantity = eServiceBDetail.Quantity;

                // If key fields change, it’s a delete-and-insert operation
                if (eServiceBDetail.DetailID != existingEServiceBDetail.DetailID || eServiceBDetail.EServiceID != existingEServiceBDetail.EServiceID)
                {
                    var newBookingDetail = context.BookingDetails.Find(eServiceBDetail.DetailID);
                    if (newBookingDetail == null)
                    {
                        throw new Exception("Invalid DetailID.");
                    }
                    var newExtraService = context.ExtraServices.Find(eServiceBDetail.EServiceID);
                    if (newExtraService == null)
                    {
                        throw new Exception("Invalid EServiceID.");
                    }
                    existingEServiceBDetail.DetailID = eServiceBDetail.DetailID;
                    existingEServiceBDetail.EServiceID = eServiceBDetail.EServiceID;
                    existingEServiceBDetail.BookingDetail = newBookingDetail;
                    existingEServiceBDetail.ExtraService = newExtraService;
                }

                context.SaveChanges();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static void DeleteEServiceBDetail(EService_BDetail eServiceBDetail)
        {
            try
            {
                using var context = new HotelDbContext();
                var existingEServiceBDetail = context.EService_BDetails
                    .SingleOrDefault(esbd => esbd.DetailID == eServiceBDetail.DetailID && esbd.EServiceID == eServiceBDetail.EServiceID);
                if (existingEServiceBDetail != null)
                {
                    context.EService_BDetails.Remove(existingEServiceBDetail);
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