using BusinessObjects.Entities;
using DataAccessObjects;
using System.Collections.Generic;

namespace Repositories
{
    public class PaymentCardRepository : IPaymentCardRepository
    {
        public List<PaymentCard> GetPaymentCards() => PaymentCardDAO.GetPaymentCards();
        public PaymentCard GetPaymentCardByPAN(string pan) => PaymentCardDAO.GetPaymentCardByPAN(pan);
        public void SavePaymentCard(PaymentCard paymentCard) => PaymentCardDAO.SavePaymentCard(paymentCard);
        public void UpdatePaymentCard(PaymentCard paymentCard) => PaymentCardDAO.UpdatePaymentCard(paymentCard);
        public void DeletePaymentCard(PaymentCard paymentCard) => PaymentCardDAO.DeletePaymentCard(paymentCard);
    }
}