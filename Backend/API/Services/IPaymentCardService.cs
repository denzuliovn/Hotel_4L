using BusinessObjects.Entities;
using System.Collections.Generic;

namespace Services
{
    public interface IPaymentCardService
    {
        List<PaymentCard> GetPaymentCards();
        PaymentCard GetPaymentCardByPAN(string pan);
        void SavePaymentCard(PaymentCard paymentCard);
        void UpdatePaymentCard(PaymentCard paymentCard);
        void DeletePaymentCard(PaymentCard paymentCard);
    }
}