using System.Security.Cryptography;
using System.Text;

namespace SupermarketManagement.Helpers
{
    public class VnPayHelper
    {
        private readonly IConfiguration _config;

        public VnPayHelper(IConfiguration config)
        {
            _config = config;
        }

        public string CreatePaymentUrl(int orderId, decimal amount, string orderInfo, string returnUrl, string ipAddr)
        {
            var tmnCode = _config["VnPay:TmnCode"]!;
            var hashSecret = _config["VnPay:HashSecret"]!;
            var paymentUrl = _config["VnPay:PaymentUrl"]!;

            var createDate = DateTime.Now.ToString("yyyyMMddHHmmss");
            var expireDate = DateTime.Now.AddMinutes(15).ToString("yyyyMMddHHmmss");

            var vnpParams = new SortedDictionary<string, string>
            {
                ["vnp_Version"] = "2.1.0",
                ["vnp_Command"] = "pay",
                ["vnp_TmnCode"] = tmnCode,
                ["vnp_Amount"] = ((long)(amount * 100)).ToString(),
                ["vnp_CreateDate"] = createDate,
                ["vnp_CurrCode"] = "VND",
                ["vnp_IpAddr"] = ipAddr,
                ["vnp_Locale"] = "vn",
                ["vnp_OrderInfo"] = orderInfo,
                ["vnp_OrderType"] = "other",
                ["vnp_ReturnUrl"] = returnUrl,
                ["vnp_TxnRef"] = orderId.ToString(),
                ["vnp_ExpireDate"] = expireDate
            };

            var queryString = string.Join("&", vnpParams.Select(kv =>
                $"{Uri.EscapeDataString(kv.Key)}={Uri.EscapeDataString(kv.Value)}"));

            var signData = string.Join("&", vnpParams.Select(kv => $"{kv.Key}={kv.Value}"));
            var secureHash = HmacSha512(hashSecret, signData);

            return $"{paymentUrl}?{queryString}&vnp_SecureHash={secureHash}";
        }

        public bool ValidateCallback(IQueryCollection query)
        {
            var hashSecret = _config["VnPay:HashSecret"]!;
            var vnpSecureHash = query["vnp_SecureHash"].ToString();

            var fields = query
                .Where(kv => kv.Key.StartsWith("vnp_") && kv.Key != "vnp_SecureHash" && kv.Key != "vnp_SecureHashType")
                .OrderBy(kv => kv.Key)
                .ToDictionary(kv => kv.Key, kv => kv.Value.ToString());

            var signData = string.Join("&", fields.Select(kv => $"{kv.Key}={kv.Value}"));
            var checkHash = HmacSha512(hashSecret, signData);

            return string.Equals(checkHash, vnpSecureHash, StringComparison.OrdinalIgnoreCase);
        }

        private static string HmacSha512(string key, string data)
        {
            using var hmac = new HMACSHA512(Encoding.UTF8.GetBytes(key));
            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
            return BitConverter.ToString(hash).Replace("-", "").ToLower();
        }
    }
}
