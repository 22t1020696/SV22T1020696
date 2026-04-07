namespace SV22T1020696.Admin.AppCodes
{
    /// <summary>
    /// Bieeur dieenx keets quar tra ve cua cac API dangj (json)
    /// </summary>
    public class ApiResult
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="code"></param>
        /// <param name="message"></param>
        public ApiResult(int code, string message = "")
        {
            Code = code;
            Message = message;
        }
        /// <summary>
        /// Mã thông báo kết quả (nếu là 0 tức là lỗi hoặc k thành công
        /// </summary>
        public int Code { get; set; }
        /// <summary>
        /// Thông báo lỗi nếu có
        /// </summary>
        public string Message { get; set; } = "";
    }
}
