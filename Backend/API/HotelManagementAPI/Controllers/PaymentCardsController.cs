using BusinessObjects.Entities;
using Microsoft.AspNetCore.Mvc;
using Services;
using HotelManagementAPI.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HotelManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentCardsController : ControllerBase
    {
        private readonly IPaymentCardService _paymentCardService;

        public PaymentCardsController(IPaymentCardService paymentCardService)
        {
            _paymentCardService = paymentCardService;
        }

        // GET: api/PaymentCards
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PaymentCard>>> GetPaymentCards()
        {
            var paymentCards = _paymentCardService.GetPaymentCards();
            return Ok(paymentCards);
        }

        // GET: api/PaymentCards/PAN123456789
        [HttpGet("{pan}")]
        public async Task<ActionResult<PaymentCard>> GetPaymentCard(string pan)
        {
            var paymentCard = _paymentCardService.GetPaymentCardByPAN(pan);
            if (paymentCard == null)
            {
                return NotFound($"PaymentCard with PAN '{pan}' not found.");
            }
            return Ok(paymentCard);
        }

        // POST: api/PaymentCards
        // [HttpPost]
        // public async Task<ActionResult<PaymentCard>> PostPaymentCard([FromBody] PaymentCardDTO paymentCardDto)
        // {
        //     if (paymentCardDto == null || string.IsNullOrEmpty(paymentCardDto.PAN))
        //     {
        //         return BadRequest("PAN is required.");
        //     }
        //     if (paymentCardDto.PAN.Length > 19)
        //     {
        //         return BadRequest("PAN must be 19 characters or less.");
        //     }

        //     var paymentCard = new PaymentCard
        //     {
        //         PAN = paymentCardDto.PAN,
        //         CardHolder = paymentCardDto.CardHolder ?? throw new ArgumentNullException(nameof(paymentCardDto.CardHolder), "CardHolder is required."),
        //         Bank = paymentCardDto.Bank ?? throw new ArgumentNullException(nameof(paymentCardDto.Bank), "Bank is required."),
        //         ExpireDate = paymentCardDto.ExpireDate,
        //         CustomerID = paymentCardDto.CustomerID
        //     };

        //     try
        //     {
        //         _paymentCardService.SavePaymentCard(paymentCard);
        //         return CreatedAtAction(nameof(GetPaymentCard), new { pan = paymentCard.PAN }, paymentCard);
        //     }
        //     catch (Exception ex)
        //     {
        //         return StatusCode(500, $"Failed to save PaymentCard: {ex.Message}");
        //     }
        // }

        // PUT: api/PaymentCards/PAN123456789
        [HttpPut("{pan}")]
        public async Task<IActionResult> PutPaymentCard(string pan, [FromBody] PaymentCardDTO paymentCardDto)
        {
            if (paymentCardDto == null)
            {
                return BadRequest("PaymentCard data is required.");
            }

            var existingPaymentCard = _paymentCardService.GetPaymentCardByPAN(pan);
            if (existingPaymentCard == null)
            {
                return NotFound($"PaymentCard with PAN '{pan}' not found.");
            }

            existingPaymentCard.CardHolder = paymentCardDto.CardHolder != null ? paymentCardDto.CardHolder : existingPaymentCard.CardHolder;
            existingPaymentCard.Bank = paymentCardDto.Bank != null ? paymentCardDto.Bank : existingPaymentCard.Bank;
            existingPaymentCard.ExpireDate = paymentCardDto.ExpireDate != null ? paymentCardDto.ExpireDate.Value : existingPaymentCard.ExpireDate;
            existingPaymentCard.CustomerID = paymentCardDto.CustomerID != null ? paymentCardDto.CustomerID : existingPaymentCard.CustomerID;

            try
            {
                _paymentCardService.UpdatePaymentCard(existingPaymentCard);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Failed to update PaymentCard: {ex.Message}");
            }
        }

        // DELETE: api/PaymentCards/PAN123456789
        [HttpDelete("{pan}")]
        public async Task<IActionResult> DeletePaymentCard(string pan)
        {
            var paymentCard = _paymentCardService.GetPaymentCardByPAN(pan);
            if (paymentCard == null)
            {
                return NotFound($"PaymentCard with PAN '{pan}' not found.");
            }

            try
            {
                _paymentCardService.DeletePaymentCard(paymentCard);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Failed to delete PaymentCard: {ex.Message}");
            }
        }
    }
}