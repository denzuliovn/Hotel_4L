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
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentService _paymentService;

        public PaymentsController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        // GET: api/Payments
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Payment>>> GetPayments()
        {
            var payments = _paymentService.GetPayments();
            return Ok(payments);
        }

        // GET: api/Payments/PAY123456789
        [HttpGet("{id}")]
        public async Task<ActionResult<Payment>> GetPayment(string id)
        {
            var payment = _paymentService.GetPaymentById(id);
            if (payment == null)
            {
                return NotFound($"Payment with ID '{id}' not found.");
            }
            return Ok(payment);
        }

        // POST: api/Payments
        [HttpPost]
        public async Task<ActionResult<Payment>> PostPayment([FromBody] PaymentDTO paymentDto)
        {
            if (paymentDto == null || string.IsNullOrEmpty(paymentDto.PaymentID))
            {
                return BadRequest("PaymentID is required.");
            }
            if (paymentDto.PaymentID.Length > 20)
            {
                return BadRequest("PaymentID must be 20 characters or less.");
            }
            if (string.IsNullOrEmpty(paymentDto.BookingID))
            {
                return BadRequest("BookingID is required.");
            }

            var payment = new Payment
            {
                PaymentID = paymentDto.PaymentID,
                PaymentTime = paymentDto.PaymentTime ?? DateTime.Now,
                Method = paymentDto.Method,
                Details = paymentDto.Details ?? "No details provided",
                TotalAmount = paymentDto.TotalAmount != null ? paymentDto.TotalAmount.Value : 0.0,
                PAN = paymentDto.PAN,
                BookingID = paymentDto.BookingID
            };

            try
            {
                _paymentService.SavePayment(payment);
                return CreatedAtAction(nameof(GetPayment), new { id = payment.PaymentID }, payment);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Failed to save Payment: {ex.Message}");
            }
        }

        // PUT: api/Payments/PAY123456789
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPayment(string id, [FromBody] PaymentDTO paymentDto)
        {
            if (paymentDto == null)
            {
                return BadRequest("Payment data is required.");
            }

            var existingPayment = _paymentService.GetPaymentById(id);
            if (existingPayment == null)
            {
                return NotFound($"Payment with ID '{id}' not found.");
            }

            existingPayment.PaymentTime = paymentDto.PaymentTime != null ? paymentDto.PaymentTime.Value : existingPayment.PaymentTime;
            existingPayment.Method = paymentDto.Method != null ? paymentDto.Method : existingPayment.Method;
            existingPayment.Details = paymentDto.Details != null ? paymentDto.Details : existingPayment.Details;
            existingPayment.TotalAmount = paymentDto.TotalAmount != null ? paymentDto.TotalAmount.Value : (existingPayment.TotalAmount != null ? existingPayment.TotalAmount.Value : 0.0);
            existingPayment.PAN = paymentDto.PAN != null ? paymentDto.PAN : existingPayment.PAN;
            existingPayment.BookingID = paymentDto.BookingID != null ? paymentDto.BookingID : existingPayment.BookingID;

            try
            {
                _paymentService.UpdatePayment(existingPayment);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Failed to update Payment: {ex.Message}");
            }
        }

        // DELETE: api/Payments/PAY123456789
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePayment(string id)
        {
            var payment = _paymentService.GetPaymentById(id);
            if (payment == null)
            {
                return NotFound($"Payment with ID '{id}' not found.");
            }

            try
            {
                _paymentService.DeletePayment(payment);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Failed to delete Payment: {ex.Message}");
            }
        }
    }
}