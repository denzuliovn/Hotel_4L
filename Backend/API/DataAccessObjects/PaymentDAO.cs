using BusinessObjects.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

namespace DataAccessObjects
{
    public class PaymentDAO
    {
        public static List<Payment> GetPayments()
        {
            try
            {
                using var db = new HotelDbContext();
                return db.Payments
                    .Include(p => p.PaymentCard)
                    .Include(p => p.Booking)
                    .ToList();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static Payment GetPaymentById(string id)
        {
            try
            {
                using var db = new HotelDbContext();
                return db.Payments
                    .Include(p => p.PaymentCard)
                    .Include(p => p.Booking)
                    .FirstOrDefault(p => p.PaymentID == id);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static void SavePayment(Payment payment)
        {
            try
            {
                using var context = new HotelDbContext();
                // Validate PaymentCard if PAN is provided
                if (payment.PAN != null)
                {
                    var existingPaymentCard = context.PaymentCards.Find(payment.PAN);
                    if (existingPaymentCard == null)
                    {
                        throw new Exception("Invalid PaymentCard PAN.");
                    }
                    payment.PaymentCard = existingPaymentCard;
                }
                // Validate Booking
                var existingBooking = context.Bookings.Find(payment.BookingID);
                if (existingBooking == null)
                {
                    throw new Exception("Invalid BookingID.");
                }
                payment.Booking = existingBooking;

                context.Payments.Add(payment);
                context.SaveChanges();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static void UpdatePayment(Payment payment)
        {
            try
            {
                using var context = new HotelDbContext();
                var existingPayment = context.Payments
                    .Include(p => p.PaymentCard)
                    .Include(p => p.Booking)
                    .FirstOrDefault(p => p.PaymentID == payment.PaymentID);

                if (existingPayment == null)
                {
                    throw new Exception($"Payment with ID '{payment.PaymentID}' not found.");
                }

                // Update fields
                existingPayment.PaymentTime = payment.PaymentTime;
                existingPayment.Method = payment.Method;
                existingPayment.Details = payment.Details;
                existingPayment.TotalAmount = payment.TotalAmount;

                // Update PaymentCard if PAN changes
                if (payment.PAN != existingPayment.PAN)
                {
                    var paymentCard = payment.PAN != null ? context.PaymentCards.Find(payment.PAN) : null;
                    if (payment.PAN != null && paymentCard == null)
                    {
                        throw new Exception("Invalid PaymentCard PAN.");
                    }
                    existingPayment.PAN = payment.PAN;
                    existingPayment.PaymentCard = paymentCard;
                }

                // Update Booking if BookingID changes
                if (payment.BookingID != existingPayment.BookingID)
                {
                    var booking = context.Bookings.Find(payment.BookingID);
                    if (booking == null)
                    {
                        throw new Exception("Invalid BookingID.");
                    }
                    existingPayment.BookingID = payment.BookingID;
                    existingPayment.Booking = booking;
                }

                context.SaveChanges();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static void DeletePayment(Payment payment)
        {
            try
            {
                using var context = new HotelDbContext();
                var existingPayment = context.Payments
                    .SingleOrDefault(p => p.PaymentID == payment.PaymentID);
                if (existingPayment != null)
                {
                    context.Payments.Remove(existingPayment);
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