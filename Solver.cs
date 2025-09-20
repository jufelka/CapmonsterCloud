using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zennolab.CapMonsterCloud;
using Zennolab.CapMonsterCloud.Requests;
using Zennolab.CapMonsterCloud.Responses;

namespace CapmonsterCloud
{
    public class Solver
    {
        public ICapMonsterCloudClient CmCloudClient { get; set; }

        public Solver(string apiKey)
        {
            var clientOptions = new ClientOptions
            {
                ClientKey = apiKey
            };

            CmCloudClient = CapMonsterCloudClientFactory.Create(clientOptions);
        }

        public async Task SolveCaptcha(CaptchaType captchaType)
        {
            

            
        }

        private async Task<CaptchaResult<GeeTestResponse>> GeeTestV4(string websiteUrl, string captchaId, string proxy = "")
        {
            var geetestRequest = new GeeTestRequest
            {
                WebsiteUrl = websiteUrl,
                Gt = captchaId,
                Version = 4,
                InitParameters = new Dictionary<string, string> { { "riskType", "slide" } },
                Proxy = Utils.ProxyHandler(proxy)
            };

            var result = await CmCloudClient.SolveAsync(geetestRequest);

            return result;
        }

        private async Task<CaptchaResult<HCaptchaResponse>> HCaptcha(string websiteUrl, string siteKey, string proxy = "")
        {
            var hcaptchaRequest = new HCaptchaRequest
            {
                WebsiteUrl = websiteUrl,
                WebsiteKey = siteKey,
                Proxy = Utils.ProxyHandler(proxy)
            };

            var result = await CmCloudClient.SolveAsync(hcaptchaRequest);

            return result;
        }

        private async Task<CaptchaResult<RecaptchaV2Response>> RecaptchaV2(string websiteUrl, string siteKey, string proxy = "")
        {
            var recaptchaV2Request = new RecaptchaV2Request
            {
                WebsiteUrl = websiteUrl,
                WebsiteKey = siteKey,
                Proxy = Utils.ProxyHandler(proxy)
            };

            var result = await CmCloudClient.SolveAsync(recaptchaV2Request);

            return result;
        }

        private async Task<CaptchaResult<RecaptchaV3Response>> RecaptchaV3(string websiteUrl, string siteKey, float minScore = 0.3f, string proxy = "")
        {
            var recaptchaV3Request = new RecaptchaV3Request
            {
                WebsiteUrl = websiteUrl,
                WebsiteKey = siteKey,
                MinScore = minScore,
                Proxy = Utils.ProxyHandler(proxy)
            };
            var result = await CmCloudClient.SolveAsync(recaptchaV3Request);
            string error = result.Error.ToString();
            if (!string.IsNullOrEmpty(error))
            {
                Console.WriteLine(result.Error);
                throw new Exception(error);
            }
            return result;
        }
    }
}
