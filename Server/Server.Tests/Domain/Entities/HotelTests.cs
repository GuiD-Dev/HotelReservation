using FluentAssertions;
using Server.Domain.Entities;
using Server.Domain.Exceptions;
using Server.Domain.ValueObjects;

namespace Server.Tests.Domain.Entities;

public class HotelTests : IBaseTests
{
  [Fact]
  public void Should_Create_Entity()
  {
    var address = new Address(123, "Main St", "Springfield", "IL", "USA", "62701");

    var hotel = new Hotel(address);

    hotel.Address.Should().Be(address);
  }

  [Theory]
  [InlineData(null, "Address must be provided")]
  public void Should_Throw_Exception_When_Invalid_Parameters(params object[] parameters)
  {
    var address = (object?)parameters[0];

    var exception = Assert.Throws<DomainException>(() => new Hotel(address as Address));

    var expectedMessage = (string)parameters[1];
    exception.Message.Should().Be(expectedMessage);
  }
}
