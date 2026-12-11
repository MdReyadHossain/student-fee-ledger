using backend_asp_template.Helpers.Constants;
using backend_asp_template.Helpers.Utils;
using backend_asp_template.Interfaces.Service;
using backend_asp_template.Models;
using Microsoft.AspNetCore.DataProtection;
using Nancy;
using System.Collections.Specialized;

namespace backend_asp_template.Services
{
    public class PaymentGatewayService : IPaymentGatewayService
    {
        private readonly string storeId, storePassword, sslBaseUrl;
        public PaymentGatewayService(IConfiguration config, IWebHostEnvironment env)
        {
            if (env.IsProduction())
            {
                this.storeId = config[CoreConstant.ENV_SSLCOMMERZ_STORE_ID]!;
                this.storePassword = config[CoreConstant.ENV_SSLCOMMERZ_STORE_PASS]!;
                this.sslBaseUrl = config[CoreConstant.ENV_SSLCOMMERZ_BASE_URL]!;
            }
            else
            {
                DotNetEnv.Env.Load();

                this.storeId = Environment.GetEnvironmentVariable(CoreConstant.ENV_SSLCOMMERZ_STORE_ID)!;
                this.storePassword = Environment.GetEnvironmentVariable(CoreConstant.ENV_SSLCOMMERZ_STORE_PASS)!;
                this.sslBaseUrl = Environment.GetEnvironmentVariable(CoreConstant.ENV_SSLCOMMERZ_BASE_URL)!;
            }
        }

        public ServiceReturn<object> Checkout()
        {
            var productName = "HP Pavilion Series Laptop";
            var price = 85000;

            var transId = CoreUtils.GenerateTransactionId();
            var PostData = new NameValueCollection
            {
                { "total_amount", $"{price}" },
                { "tran_id", transId },
                { "success_url", "/Cart/CheckoutConfirmation" },
                { "fail_url", "/Cart/CheckoutFail" },
                { "cancel_url", "/Cart/CheckoutCancel" },
                { "version", "3.00" },
                { "cus_name", "ABC XY" },
                { "cus_email", "abc.xyz@mail.co" },
                { "cus_add1", "Address Line On" },
                { "cus_add2", "Address Line Tw" },
                { "cus_city", "City Nam" },
                { "cus_state", "State Nam" },
                { "cus_postcode", "Post Cod" },
                { "cus_country", "Countr" },
                { "cus_phone", "0111111111" },
                { "cus_fax", "0171111111" },
                { "ship_name", "ABC XY" },
                { "ship_add1", "Address Line On" },
                { "ship_add2", "Address Line Tw" },
                { "ship_city", "City Nam" },
                { "ship_state", "State Nam" },
                { "ship_postcode", "Post Cod" },
                { "ship_country", "Countr" },
                { "value_a", "ref00" },
                { "value_b", "ref00" },
                { "value_c", "ref00" },
                { "value_d", "ref00" },
                { "shipping_method", "NO" },
                { "num_of_item", "1" },
                { "product_name", $"{productName}" },
                { "product_profile", "general" },
                { "product_category", "Demo" }
            };

            var isSandboxMood = true;

            PaymentGateway sslcz = new PaymentGateway(storeId, storePassword, isSandboxMood);

            string response = sslcz.InitiateTransaction(PostData);
            return new ServiceReturn<object>
            {
                Success = true,
                Message = "Successfully initiated payment",
                Data = new
                {
                    Url = response
                }
            };
        }

        public ServiceReturn<object> CheckoutCancel()
        {
            return new ServiceReturn<object>
            {
                Success = true,
                Message = "Payment has canceled",
                Data = null!
            };
        }

        public ServiceReturn<object> CheckoutFailed()
        {
            return new ServiceReturn<object>
            {
                Success = true,
                Message = "Payment has been failed",
                Data = null!
            };
        }

        public async Task<ServiceReturn<object>> CheckoutSuccessfull()
        {
            return new ServiceReturn<object>
            {
                Success = true,
                Message = "Payment has successfully done",
                Data = null!
            };
        }
    }
}
