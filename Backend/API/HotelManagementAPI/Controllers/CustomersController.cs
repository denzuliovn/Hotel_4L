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
    public class CustomersController : ControllerBase
    {
        private readonly ICustomerService _customerService;
        private readonly IPaymentCardService _paymentCardService; // Added for PaymentCard creation

        public CustomersController(ICustomerService customerService, IPaymentCardService paymentCardService)
        {
            _customerService = customerService;
            _paymentCardService = paymentCardService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Customer>>> GetCustomers()
        {
            var customers = _customerService.GetCustomers();
            return Ok(customers);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Customer>> GetCustomer(string id)
        {
            var customer = _customerService.GetCustomerById(id);
            if (customer == null)
            {
                return NotFound($"Customer with ID '{id}' not found.");
            }
            return Ok(customer);
        }

        [HttpPost]
        public async Task<ActionResult<Customer>> PostCustomer([FromBody] CustomerDTO customerDto)
        {
            if (customerDto == null || string.IsNullOrEmpty(customerDto.CustomerID))
            {
                return BadRequest("CustomerID is required.");
            }
            if (customerDto.CustomerID.Length > 9)
            {
                return BadRequest("CustomerID must be 9 characters or less.");
            }

            // Step 1: Create Customer with PAN as null
            var customer = new Customer
            {
                CustomerID = customerDto.CustomerID,
                CName = customerDto.CName ?? "Unnamed",
                Gender = customerDto.Gender,
                Email = customerDto.Email ?? throw new ArgumentNullException(nameof(customerDto.Email), "Email is required."),
                DOB = customerDto.DOB,
                Phone = customerDto.Phone ?? throw new ArgumentNullException(nameof(customerDto.Phone), "Phone is required."),
                Address = customerDto.Address ?? "Unknown",
                IDCard = customerDto.IDCard ?? throw new ArgumentNullException(nameof(customerDto.IDCard), "IDCard is required."),
                Point = customerDto.Point != null ? customerDto.Point.Value : 0,
                PAN = null, // Explicitly null at first
                Bookings = new List<Booking>()
            };

            try
            {
                // Save the customer without a PaymentCard
                _customerService.SaveCustomer(customer);

                // Step 2: If PaymentCard details are provided, create it and link it
                if (!string.IsNullOrEmpty(customerDto.PAN))
                {
                    var paymentCard = new PaymentCard
                    {
                        PAN = customerDto.PAN,
                        CardHolder = customerDto.CardHolder ?? throw new ArgumentNullException(nameof(customerDto.CardHolder), "CardHolder is required when PAN is provided."),
                        Bank = customerDto.Bank ?? throw new ArgumentNullException(nameof(customerDto.Bank), "Bank is required when PAN is provided."),
                        ExpireDate = customerDto.ExpireDate,
                        CustomerID = customer.CustomerID
                    };

                    _paymentCardService.SavePaymentCard(paymentCard);

                    // Step 3: Update Customer with the new PAN
                    customer.PAN = paymentCard.PAN;
                    _customerService.UpdateCustomer(customer);
                }

                return CreatedAtAction(nameof(GetCustomer), new { id = customer.CustomerID }, customer);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Failed to save customer: {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutCustomer(string id, [FromBody] CustomerDTO customerDto)
        {
            if (customerDto == null)
            {
                return BadRequest("Customer data is required.");
            }

            var existingCustomer = _customerService.GetCustomerById(id);
            if (existingCustomer == null)
            {
                return NotFound($"Customer with ID '{id}' not found.");
            }

            existingCustomer.CName = customerDto.CName != null ? customerDto.CName : existingCustomer.CName;
            existingCustomer.Gender = customerDto.Gender != null ? customerDto.Gender : existingCustomer.Gender;
            existingCustomer.Email = customerDto.Email != null ? customerDto.Email : existingCustomer.Email;
            existingCustomer.DOB = customerDto.DOB != null ? customerDto.DOB.Value : existingCustomer.DOB;
            existingCustomer.Phone = customerDto.Phone != null ? customerDto.Phone : existingCustomer.Phone;
            existingCustomer.Address = customerDto.Address != null ? customerDto.Address : existingCustomer.Address;
            existingCustomer.IDCard = customerDto.IDCard != null ? customerDto.IDCard : existingCustomer.IDCard;
            existingCustomer.Point = customerDto.Point != null ? customerDto.Point.Value : (existingCustomer.Point != null ? existingCustomer.Point.Value : 0);

            // Handle PaymentCard update separately if PAN changes
            if (customerDto.PAN != null && customerDto.PAN != existingCustomer.PAN)
            {
                var paymentCard = _paymentCardService.GetPaymentCardByPAN(customerDto.PAN);
                if (paymentCard == null)
                {
                    paymentCard = new PaymentCard
                    {
                        PAN = customerDto.PAN,
                        CardHolder = customerDto.CardHolder ?? "Unknown",
                        Bank = customerDto.Bank ?? "Unknown",
                        ExpireDate = customerDto.ExpireDate,
                        CustomerID = existingCustomer.CustomerID
                    };
                    _paymentCardService.SavePaymentCard(paymentCard);
                }
                existingCustomer.PAN = customerDto.PAN;
            }

            try
            {
                _customerService.UpdateCustomer(existingCustomer);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Failed to update customer: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCustomer(string id)
        {
            var customer = _customerService.GetCustomerById(id);
            if (customer == null)
            {
                return NotFound($"Customer with ID '{id}' not found.");
            }

            try
            {
                _customerService.DeleteCustomer(customer);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Failed to delete customer: {ex.Message}");
            }
        }
    }
}