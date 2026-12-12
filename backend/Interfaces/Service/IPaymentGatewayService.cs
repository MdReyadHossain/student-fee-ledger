using backend.Helpers.Utils;

namespace backend.Interfaces.Service
{
    public interface IPaymentGatewayService
    {
        ServiceReturn<object> Checkout();
        Task<ServiceReturn<object>> CheckoutSuccessfull();
        ServiceReturn<object> CheckoutFailed();
        ServiceReturn<object> CheckoutCancel();
    }
}
