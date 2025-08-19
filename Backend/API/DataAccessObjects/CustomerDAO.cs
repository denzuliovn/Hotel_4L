using BusinessObjects.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

namespace DataAccessObjects
{
    public class CustomerDAO
    {
        public static List<Customer> GetCustomers()
        {
            try
            {
                using var db = new HotelDbContext();
                return db.Customers
                    .Include(c => c.PaymentCard)
                    .Include(c => c.Bookings)
                    .ToList();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static Customer GetCustomerById(string id)
        {
            try
            {
                using var db = new HotelDbContext();
                return db.Customers
                    .Include(c => c.PaymentCard)
                    .Include(c => c.Bookings)
                    .FirstOrDefault(c => c.CustomerID == id);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static void SaveCustomer(Customer customer)
        {
            try
            {
                using var context = new HotelDbContext();
                if (customer.PAN != null)
                {
                    var existingPaymentCard = context.PaymentCards.Find(customer.PAN);
                    if (existingPaymentCard == null)
                    {
                        throw new Exception("Invalid PaymentCard PAN.");
                    }
                    customer.PaymentCard = existingPaymentCard;
                }
                context.Customers.Add(customer);
                context.SaveChanges();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static void UpdateCustomer(Customer customer)
        {
            try
            {
                using var context = new HotelDbContext();
                var existingCustomer = context.Customers
                    .Include(c => c.PaymentCard)
                    .FirstOrDefault(c => c.CustomerID == customer.CustomerID);

                if (existingCustomer == null)
                {
                    throw new Exception($"Customer with ID '{customer.CustomerID}' not found.");
                }

                // Update fields
                existingCustomer.CName = customer.CName;
                existingCustomer.Gender = customer.Gender;
                existingCustomer.Email = customer.Email;
                existingCustomer.DOB = customer.DOB;
                existingCustomer.Phone = customer.Phone;
                existingCustomer.Address = customer.Address;
                existingCustomer.IDCard = customer.IDCard;
                existingCustomer.Point = customer.Point;

                if (customer.PAN != existingCustomer.PAN)
                {
                    var paymentCard = context.PaymentCards.Find(customer.PAN);
                    if (customer.PAN != null && paymentCard == null)
                    {
                        throw new Exception("Invalid PaymentCard PAN.");
                    }
                    existingCustomer.PAN = customer.PAN;
                    existingCustomer.PaymentCard = paymentCard;
                }

                context.SaveChanges();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static void DeleteCustomer(Customer customer)
        {
            try
            {
                using var context = new HotelDbContext();
                var existingCustomer = context.Customers
                    .SingleOrDefault(c => c.CustomerID == customer.CustomerID);
                if (existingCustomer != null)
                {
                    context.Customers.Remove(existingCustomer);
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