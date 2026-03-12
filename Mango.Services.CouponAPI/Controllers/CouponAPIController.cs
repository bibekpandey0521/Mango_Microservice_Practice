using Mango.Services.CouponAPI.Data;
using Mango.Services.CouponAPI.Models;
using Mango.Services.CouponAPI.Models.Dto;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Mango.Services.CouponAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CouponAPIController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly ResponseDto _response;
        public CouponAPIController(AppDbContext db)
        {
            _db = db;
            _response = new ResponseDto();
        }

        [HttpGet]
        public ResponseDto Get()
        {
            try
            {
                IEnumerable<Coupon> objList = _db.Coupons.ToList();
               
                /// <summary>
                ///  ResponseDto it is returning,
                /// </summary>
                
                _response.Result = objList;
                return _response;
            }
            catch(Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }

            return _response;
        }

        [HttpGet]
        [Route("{id:int}")]
        public object Get(int id)
        {
            try
            {
                /// <summary>
                /// IEnumerable for List of Coupons.
                /// </summary>                
                /// IEnumerable<Coupon> objList = _db.Coupons.ToList

                Coupon obj = _db.Coupons.First(u => u.CouponId == id);
                /// <summary>
                ///  Manual Mapping

                    //CouponDto couponDto = new CouponDto()
                    //{
                    //    CouponId = obj.CouponId,
                    //    CouponCode = obj.CouponCode,
                    //    DiscountAmount = obj.DiscountAmount,
                    //    MinAmount = obj.MinAmount,
                    //};
                /// </summary>
                _response.Result = obj;
                return obj;
            }
            catch (Exception ex) 
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }
            return _response;
        }
    }
}
