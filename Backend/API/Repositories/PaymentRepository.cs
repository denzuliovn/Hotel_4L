using BusinessObjects.Entities;
using DataAccessObjects;
using System.Collections.Generic;

namespace Repositories
{
    public class PaymentRepository : IPaymentRepository
    {
        public List<Payment> GetPayments() => PaymentDAO.GetPayments();
        public Payment GetPaymentById(string id) => PaymentDAO.GetPaymentById(id);
        public void SavePayment(Payment payment) => PaymentDAO.SavePayment(payment);
        public void UpdatePayment(Payment payment) => PaymentDAO.UpdatePayment(payment);
        public void DeletePayment(Payment payment) => PaymentDAO.DeletePayment(payment);
    }
}