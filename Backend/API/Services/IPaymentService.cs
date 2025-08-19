using BusinessObjects.Entities;
using System.Collections.Generic;

namespace Services
{
    public interface IPaymentService
    {
        List<Payment> GetPayments();
        Payment GetPaymentById(string id);
        void SavePayment(Payment payment);
        void UpdatePayment(Payment payment);
        void DeletePayment(Payment payment);
    }
}