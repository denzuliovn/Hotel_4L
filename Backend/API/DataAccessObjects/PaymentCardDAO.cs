using BusinessObjects.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

namespace DataAccessObjects
{
    public class PaymentCardDAO
    {
        public static List<PaymentCard> GetPaymentCards()
        {
            try
            {
                using var db = new HotelDbContext();
                return db.PaymentCards
                    .Include(pc => pc.Customer)
                    .ToList();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static PaymentCard GetPaymentCardByPAN(string pan)
        {
            try
            {
                using var db = new HotelDbContext();
                return db.PaymentCards
                    .Include(pc => pc.Customer)
                    .FirstOrDefault(pc => pc.PAN == pan);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static void SavePaymentCard(PaymentCard paymentCard)
        {
            try
            {
                using var context = new HotelDbContext();
                if (paymentCard.CustomerID != null)
                {
                    var existingCustomer = context.Customers.Find(paymentCard.CustomerID);
                    if (existingCustomer == null)
                    {
                        throw new Exception("Invalid CustomerID.");
                    }
                    paymentCard.Customer = existingCustomer;
                }
                context.PaymentCards.Add(paymentCard);
                context.SaveChanges();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static void UpdatePaymentCard(PaymentCard paymentCard)
        {
            try
            {
                using var context = new HotelDbContext();
                var existingPaymentCard = context.PaymentCards
                    .Include(pc => pc.Customer)
                    .FirstOrDefault(pc => pc.PAN == paymentCard.PAN);

                if (existingPaymentCard == null)
                {
                    throw new Exception($"PaymentCard with PAN '{paymentCard.PAN}' not found.");
                }

                // Update fields
                existingPaymentCard.CardHolder = paymentCard.CardHolder;
                existingPaymentCard.Bank = paymentCard.Bank;
                existingPaymentCard.ExpireDate = paymentCard.ExpireDate;

                if (paymentCard.CustomerID != existingPaymentCard.CustomerID)
                {
                    var customer = context.Customers.Find(paymentCard.CustomerID);
                    if (paymentCard.CustomerID != null && customer == null)
                    {
                        throw new Exception("Invalid CustomerID.");
                    }
                    existingPaymentCard.CustomerID = paymentCard.CustomerID;
                    existingPaymentCard.Customer = customer;
                }

                context.SaveChanges();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static void DeletePaymentCard(PaymentCard paymentCard)
        {
            try
            {
                using var context = new HotelDbContext();
                var existingPaymentCard = context.PaymentCards
                    .SingleOrDefault(pc => pc.PAN == paymentCard.PAN);
                if (existingPaymentCard != null)
                {
                    context.PaymentCards.Remove(existingPaymentCard);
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