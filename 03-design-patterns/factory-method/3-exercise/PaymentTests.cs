using DesignPatterns.FactoryMethod;

namespace DesignPatterns.Tests.FactoryMethod;

public class PaymentGatewayFactoryTests
{
    private sealed class FakeGateway : IPaymentGateway
    {
        public PaymentResult Pay(decimal amount) => new(true, "");
    }

    [Theory]
    [InlineData(PaymentMethod.Momo, typeof(MomoGateway))]
    [InlineData(PaymentMethod.VnPay, typeof(VnPayGateway))]
    [InlineData(PaymentMethod.Cod, typeof(CodGateway))]
    public void Create_DefaultFactory_ReturnsMatchingGateway(PaymentMethod method, Type expected) =>
        Assert.IsType(expected, PaymentGatewayRegistration.CreateDefaultFactory().Create(method));

    [Fact]
    public void Create_NewlyRegisteredGateway_WorksWithoutChangingFactory()
    {
        var factory = new PaymentGatewayFactory();
        factory.Register(PaymentMethod.Momo, () => new FakeGateway());
        Assert.IsType<FakeGateway>(factory.Create(PaymentMethod.Momo));
    }

    [Fact]
    public void Create_UnregisteredMethod_Throws() =>
        Assert.Throws<NotSupportedException>(() => new PaymentGatewayFactory().Create(PaymentMethod.Momo));

    [Fact]
    public void Register_SameMethodTwice_Throws()
    {
        var factory = PaymentGatewayRegistration.CreateDefaultFactory();
        Assert.Throws<ArgumentException>(() => factory.Register(PaymentMethod.Cod, () => new FakeGateway()));
    }
}

public class CodGatewayTests
{
    [Theory]
    [InlineData(5_000_000, true)]
    [InlineData(5_000_001, false)]
    public void Pay_AroundLimit_AcceptsOnlyUpToLimit(decimal amount, bool expected) =>
        Assert.Equal(expected, new CodGateway().Pay(amount).Success);
}
