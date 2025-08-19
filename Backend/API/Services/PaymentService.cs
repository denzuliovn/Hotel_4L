using BusinessObjects.Entities;
using Repositories;
using System.Collections.Generic;

namespace Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _paymentRepository;

        public PaymentService(IPaymentRepository paymentRepository)
        {
            _paymentRepository = paymentRepository;
        }

        public List<Payment> GetPayments() => _paymentRepository.GetPayments();
        public Payment GetPaymentById(string id) => _paymentRepository.GetPaymentById(id);
        public void SavePayment(Payment payment) => _paymentRepository.SavePayment(payment);
        public void UpdatePayment(Payment payment) => _paymentRepository.UpdatePayment(payment);
        public void DeletePayment(Payment payment) => _paymentRepository.DeletePayment(payment);
    }
}