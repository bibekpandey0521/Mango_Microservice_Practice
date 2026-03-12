namespace Mango.Services.CouponAPI.Models.Dto
{
    public class ResponseDto
    {

        /// <summary>
        /// I am creating Result object when it is exteation from database
        /// {
        ///      "couponId": 1,
        ///      "couponCode": "100OFF",
        ///      "discountAmount": 10,
        ///      "minAmount": 20
        ///    }
        /// </summary>
        public object? Result { get; set; }
        public bool IsSuccess { get; set; } = true;
        public string Message { get; set; } = "";
    }
}
