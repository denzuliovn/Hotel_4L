using BusinessObjects.Entities;
using System.Collections.Generic;

namespace Repositories
{
    public interface IPaymentCardRepository
    {
        List<PaymentCard> GetPaymentCards();
        PaymentCard GetPaymentCardByPAN(string pan);
        void SavePaymentCard(PaymentCard paymentCard);
        void UpdatePaymentCard(PaymentCard paymentCard);
        void DeletePaymentCard(PaymentCard paymentCard);
    }
}