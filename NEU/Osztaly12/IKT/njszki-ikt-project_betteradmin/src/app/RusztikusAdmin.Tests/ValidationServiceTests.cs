using Microsoft.VisualStudio.TestTools.UnitTesting;
using RusztikusAdmin.Models;
using RusztikusAdmin.Services;

namespace RusztikusAdmin.Tests
{
    [TestClass]
    public class ValidationServiceTests
    {
        private readonly ValidationService _service = new();

        private static Booking ValidBooking() => new()
        {
            Name = "Teszt Elek",
            Email = "teszt@elek.hu",
            Phone = "+36 20 123 4567",
            Date = "2026-12-24",
            Time = "18:00",
            Guests = 4,
            TableNumber = 2,
        };

        [TestMethod]
        public void ValidBooking_Passes()
        {
            var result = _service.ValidateBooking(ValidBooking());

            Assert.IsTrue(result.Success);
            Assert.IsNull(result.Field);
        }

        [DataTestMethod]
        [DataRow("")]
        [DataRow("   ")]
        [DataRow("Al")]
        public void ShortOrEmptyName_Fails(string name)
        {
            var booking = ValidBooking();
            booking.Name = name;

            var result = _service.ValidateBooking(booking);

            Assert.IsFalse(result.Success);
            Assert.AreEqual("Name", result.Field);
        }

        [TestMethod]
        public void InvalidEmail_Fails()
        {
            var booking = ValidBooking();
            booking.Email = "nem-email";

            var result = _service.ValidateBooking(booking);

            Assert.IsFalse(result.Success);
            Assert.AreEqual("Email", result.Field);
        }

        [TestMethod]
        public void EmptyEmail_IsOptional()
        {
            var booking = ValidBooking();
            booking.Email = "";

            Assert.IsTrue(_service.ValidateBooking(booking).Success);
        }

        [DataTestMethod]
        [DataRow("+36 20 123 4567")]
        [DataRow("06-30-123-4567")]
        [DataRow("+36301234567")]
        public void HungarianPhoneNumbers_Pass(string phone)
        {
            var booking = ValidBooking();
            booking.Phone = phone;

            Assert.IsTrue(_service.ValidateBooking(booking).Success);
        }

        [DataTestMethod]
        [DataRow("")]
        [DataRow("123")]
        [DataRow("+44 20 123 4567")]
        public void InvalidPhoneNumbers_Fail(string phone)
        {
            var booking = ValidBooking();
            booking.Phone = phone;

            var result = _service.ValidateBooking(booking);

            Assert.IsFalse(result.Success);
            Assert.AreEqual("Phone", result.Field);
        }

        [TestMethod]
        public void InvalidDate_Fails()
        {
            var booking = ValidBooking();
            booking.Date = "holnap";

            var result = _service.ValidateBooking(booking);

            Assert.IsFalse(result.Success);
            Assert.AreEqual("Date", result.Field);
        }

        [DataTestMethod]
        [DataRow(0)]
        [DataRow(21)]
        public void GuestsOutOfRange_Fails(int guests)
        {
            var booking = ValidBooking();
            booking.Guests = guests;

            var result = _service.ValidateBooking(booking);

            Assert.IsFalse(result.Success);
            Assert.AreEqual("Guests", result.Field);
        }

        [DataTestMethod]
        [DataRow(1)]
        [DataRow(20)]
        public void GuestsAtLimits_Pass(int guests)
        {
            var booking = ValidBooking();
            booking.Guests = guests;

            Assert.IsTrue(_service.ValidateBooking(booking).Success);
        }

        [TestMethod]
        public void ZeroTableNumber_Fails()
        {
            var booking = ValidBooking();
            booking.TableNumber = 0;

            var result = _service.ValidateBooking(booking);

            Assert.IsFalse(result.Success);
            Assert.AreEqual("TableNumber", result.Field);
        }

        [TestMethod]
        public void MissingTableNumber_Fails()
        {
            var booking = ValidBooking();
            booking.TableNumber = null;

            var result = _service.ValidateBooking(booking);

            Assert.IsFalse(result.Success);
            Assert.AreEqual("TableNumber", result.Field);
        }

        [TestMethod]
        public void ValidMenuItem_Passes()
        {
            var item = new MenuItem { Name = "Gulyásleves", Price = 2490 };

            Assert.IsTrue(_service.ValidateMenuItem(item).Success);
        }

        [TestMethod]
        public void MenuItemWithShortName_Fails()
        {
            var item = new MenuItem { Name = "Le", Price = 100 };

            var result = _service.ValidateMenuItem(item);

            Assert.IsFalse(result.Success);
            Assert.AreEqual("Name", result.Field);
        }

        [TestMethod]
        public void MenuItemWithNegativePrice_Fails()
        {
            var item = new MenuItem { Name = "Palacsinta", Price = -1 };

            var result = _service.ValidateMenuItem(item);

            Assert.IsFalse(result.Success);
            Assert.AreEqual("Price", result.Field);
        }

        [TestMethod]
        public void FreeMenuItem_Passes()
        {
            var item = new MenuItem { Name = "Csapvíz", Price = 0 };

            Assert.IsTrue(_service.ValidateMenuItem(item).Success);
        }
    }
}
