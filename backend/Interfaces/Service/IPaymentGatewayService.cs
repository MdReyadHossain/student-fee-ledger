using backend_asp_template.Helpers.Utils;

namespace backend_asp_template.Interfaces.Service
{
    public interface IPaymentGatewayService
    {
        ServiceReturn<object> Checkout();
        Task<ServiceReturn<object>> CheckoutSuccessfull();
        ServiceReturn<object> CheckoutFailed();
        ServiceReturn<object> CheckoutCancel();
    }
}
