using System;
using System.IO;
using System.Diagnostics;
using System.Configuration;
using CardEditor.Models;

namespace CardEditor.Services
{
    public static class BrowserURL
    {
        private static string GetBrowser()
        {
            string browserPath = ConfigurationManager.AppSettings["browserPath"];
            if (!string.IsNullOrEmpty(browserPath) && File.Exists(browserPath))
            {
                return browserPath;
            }
            else
            {
                return null;
            }
        }
        public static OverallResult NavigateBrowser(string URLPath)
        {
            OverallResult result = new OverallResult();
            string browserPathFinal = GetBrowser();

            try
            {
                if (!string.IsNullOrEmpty(browserPathFinal))
                {
                    Process.Start(browserPathFinal, URLPath);
                }
                else
                {
                    Process.Start(URLPath);
                }

                result.Result = true;
                result.Messenger = string.Empty;
                return result;
            }
            catch (Exception ex)
            {
                result.Result = false;
                result.Messenger = ex.Message;
                return result;
            }
        }
    }
}
