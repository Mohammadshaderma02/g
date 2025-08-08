using Microsoft.AspNetCore.Mvc;
using GuestCheckout.Models;
using System.Diagnostics;
using System.Runtime.Versioning;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Newtonsoft.Json;

namespace GuestCheckout.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ServiceManager _serviceManager;


        public string MSISDN
        {
            get
            {
                return HttpContext.Session?.GetString("MSISDN");
            }
            set
            {
                HttpContext.Session.SetString("MSISDN", value);
            }
        }

        public PaymentTokenModel PaymentToken
        {
            get
            {
                string val = HttpContext.Session.GetString("PaymentToken");
                return JsonConvert.DeserializeObject<PaymentTokenModel>(val);
            }
            set
            {
                var val = JsonConvert.SerializeObject(value);
                HttpContext.Session.SetString("PaymentToken", val);
            }
        }
        public HomeController(ILogger<HomeController> logger, ServiceManager serviceManager)
        {
            _logger = logger;
            _serviceManager = serviceManager;
        }

        public IActionResult Index(string token)
        {
            MSISDN = string.Empty;
            if (!string.IsNullOrEmpty(token))
            {
                var result = _serviceManager.GetMSISDNByRecontractingUserToken(token);
                if (!string.IsNullOrEmpty(result) && result != "-1")
                    MSISDN = GetMsisdn079(result);
                if (!string.IsNullOrEmpty(MSISDN))
                    return RedirectToAction("Packages");
            }
            return View();
        }


        //[HttpPost]
        //public IActionResult Index(string msisdn)
        //{
        //    if (!string.IsNullOrEmpty(msisdn))
        //        MSISDN = GetMsisdn079(msisdn);

        //    if (!string.IsNullOrEmpty(MSISDN))
        //    {
        //        return RedirectToAction("Packages");
        //    }
        //    ViewBag.Invalid = true;
        //    return View();

        //}


        public IActionResult Packages()
        {
            if (!string.IsNullOrEmpty(MSISDN))
            {

                var list = _serviceManager.GetAvailableBTL(MSISDN);

                if (list != null && list.Length > 0)
                    return View(list);
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Packages(string code)
        {
            if (string.IsNullOrEmpty(MSISDN) || string.IsNullOrEmpty(code))
                return RedirectToAction("Index");

            var arr = code.Split('#');
            if (arr.Length < 6 ||
                string.IsNullOrEmpty(arr[0]) ||
                string.IsNullOrEmpty(arr[1]))
                return RedirectToAction("Index");

            var paymentToken = _serviceManager.PaymentGenerateToken079(MSISDN, arr[0]);
            if (paymentToken != null && paymentToken.Response > 0)
            {
                PaymentToken = new PaymentTokenModel
                {
                    Token = paymentToken.Token,
                    Amount = paymentToken.Amount,
                    //   Amount = decimal.Parse(arr[5]),
                    AmountWithTax = paymentToken.AmountWithTax,
                    Name = arr[1],
                    NameAr = arr[2],
                    Validity = arr.Length > 3 ? arr[3] : "",
                    ValidityAr = arr.Length > 4 ? arr[4] : "",
                    Lang = GetCurrentLang()
                };
                return RedirectToAction("Payment");
            }
            return View();
        }

        public IActionResult Payment()
        {
            if (!string.IsNullOrEmpty(MSISDN) && PaymentToken != null && !string.IsNullOrEmpty(PaymentToken.Token))
                return View(PaymentToken);

            return RedirectToAction("Index");
        }

        public IActionResult CompletePayment(string id, string resourcePath)
        {

            if (!string.IsNullOrEmpty(id) && !string.IsNullOrEmpty(MSISDN))
            {
                var result = _serviceManager.CheckTokenStatus079(id, MSISDN);
                if (result != null && result.Response == 1)
                    return RedirectToAction("ThankYou");
            }
            return View();
        }

        public IActionResult ThankYou()
        {
            if (string.IsNullOrEmpty(MSISDN))
                return RedirectToAction("Index");
            return View();
        }

        public IActionResult ChangeLanguage()
        {

            //System.Threading.Thread.CurrentThread.CurrentUICulture.
            string CurrentCulture = "";
            HttpContext.Request.Cookies.TryGetValue(CookieRequestCultureProvider.DefaultCookieName, out CurrentCulture);
            if (!string.IsNullOrEmpty(CurrentCulture) && CurrentCulture == "c=ar|uic=ar")
                HttpContext.Response.Cookies.Append(CookieRequestCultureProvider.DefaultCookieName, "c=en|uic=en");
            else
                HttpContext.Response.Cookies.Append(CookieRequestCultureProvider.DefaultCookieName, "c=ar|uic=ar");


            return Redirect(HttpContext.Request.Headers["Referer"]);
        }

        private string GetCurrentLang()
        {
            string CurrentCulture = "c=ar|uic=ar";
            HttpContext.Request.Cookies.TryGetValue(CookieRequestCultureProvider.DefaultCookieName, out CurrentCulture);
            if (!string.IsNullOrEmpty(CurrentCulture) && CurrentCulture == "c=en|uic=en")
                return "en";
            return "ar";
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public string GetMsisdn079(string MSISDN)
        {
            ulong x = 0;
            if (!string.IsNullOrEmpty(MSISDN) && ulong.TryParse(MSISDN, out x))
            {
                if (MSISDN.Trim().Length == 9 && MSISDN.Trim().StartsWith("79"))
                    MSISDN = string.Format("0{0}", MSISDN);

                else if (MSISDN.Trim().Length == 9 && MSISDN.Trim().StartsWith("4"))
                    MSISDN = string.Format("0{0}", MSISDN);

                else if (MSISDN.Trim().Length == 9 && MSISDN.Trim().StartsWith("19"))
                    MSISDN = string.Format("0{0}", MSISDN);

                else if (MSISDN.Trim().Length == 9 && MSISDN.Trim().StartsWith("70"))
                    MSISDN = string.Format("0{0}", MSISDN);

                else if (MSISDN.Trim().Length == 9 && MSISDN.Trim().StartsWith("10"))
                    MSISDN = string.Format("0{0}", MSISDN);

                else if (MSISDN.Trim().Length > 9 && (MSISDN.Trim().StartsWith("079") || MSISDN.Trim().Contains("9627")))
                    MSISDN = string.Format("0{0}", MSISDN.Substring(MSISDN.Length - 9));

                else if (MSISDN.Trim().Length > 9 && (MSISDN.Trim().StartsWith("04") || MSISDN.Trim().Contains("9624")))
                    MSISDN = string.Format("0{0}", MSISDN.Substring(MSISDN.Length - 9));

                else if (MSISDN.Trim().Length > 9 && (MSISDN.Trim().StartsWith("019") || MSISDN.Trim().Contains("96219")))
                    MSISDN = string.Format("0{0}", MSISDN.Substring(MSISDN.Length - 9));

                else if (MSISDN.Trim().Length > 9 && (MSISDN.Trim().StartsWith("070") || MSISDN.Trim().Contains("96270")))
                    MSISDN = string.Format("0{0}", MSISDN.Substring(MSISDN.Length - 9));

                else if (MSISDN.Trim().Length > 9 && (MSISDN.Trim().StartsWith("0101") || MSISDN.Trim().Contains("962101")))
                    MSISDN = string.Format("0{0}", MSISDN.Substring(MSISDN.Length - 9));
                return MSISDN;
            }
            return null;
        }
    }
}
