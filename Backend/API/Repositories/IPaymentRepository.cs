using BusinessObjects.Entities;
using System.Collections.Generic;

namespace Repositories
{
    public interface IPaymentRepository
    {
        List<Payment> GetPayments();
        Payment GetPaymentById(string id);
        void SavePayment(Payment payment);
        void UpdatePayment(Payment payment);
        void DeletePayment(Payment payment);
    }
}