using BusinessObjects.Entities;
using Repositories;
using System.Collections.Generic;

namespace Services
{
    public class PaymentCardService : IPaymentCardService
    {
        private readonly IPaymentCardRepository _paymentCardRepository;

        public PaymentCardService(IPaymentCardRepository paymentCardRepository)
        {
            _paymentCardRepository = paymentCardRepository;
        }

        public List<PaymentCard> GetPaymentCards() => _paymentCardRepository.GetPaymentCards();
        public PaymentCard GetPaymentCardByPAN(string pan) => _paymentCardRepository.GetPaymentCardByPAN(pan);
        public void SavePaymentCard(PaymentCard paymentCard) => _paymentCardRepository.SavePaymentCard(paymentCard);
        public void UpdatePaymentCard(PaymentCard paymentCard) => _paymentCardRepository.UpdatePaymentCard(paymentCard);
        public void DeletePaymentCard(PaymentCard paymentCard) => _paymentCardRepository.DeletePaymentCard(paymentCard);
    }
}