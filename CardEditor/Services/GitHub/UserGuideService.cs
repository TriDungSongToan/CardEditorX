#nullable enable
using System;
using System.Configuration;
using CardEditor.Models;
using CardEditor.ViewModels;

namespace CardEditor.Services
{
    public class UserGuideService
    {
        private static string BuildBaseUrl()
        {
            string legacyURL = ConfigurationManager.AppSettings["CardEditorXURLLegacy"];
            string repoDirPath = ConfigurationManager.AppSettings["RepoDirecGuidePath"];

            string language = ConfigViewModel.Instance.userSetting.Language;

            if (string.IsNullOrWhiteSpace(language)) language = "English";

            string baseUrl = $"{legacyURL.TrimEnd('/')}/{repoDirPath.Trim('/')}/{language}";
            baseUrl = baseUrl.Replace("/tree/", "/blob/");
            return baseUrl;
        }

        public static OverallResult BrowseMainWindow(UserGuideInfo info)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(info.CustomUrl))
                    return BrowserURL.NavigateBrowser(info.CustomUrl);

                string baseUrl = BuildBaseUrl();
                string filePath = string.Empty;

                if (string.IsNullOrWhiteSpace(info.MenuGuide) || string.IsNullOrWhiteSpace(info.Features))
                    filePath = "GettingStarted.md";
                else filePath = $"{info.MenuGuide}/{info.Features}.md";

                return BrowserURL.NavigateBrowser($"{baseUrl}/{filePath}");
            }
            catch (Exception ex)
            {
                return new OverallResult
                {
                    Result = false,
                    Messenger = ex.Message
                };
            }
        }

        public static OverallResult BrowseSingleFeatures(UserGuideInfo info)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(info.CustomUrl))
                    return BrowserURL.NavigateBrowser(info.CustomUrl);

                string baseUrl = BuildBaseUrl();
                string filePath = string.Empty;

                if (string.IsNullOrWhiteSpace(info.MenuGuide) || string.IsNullOrWhiteSpace(info.Features))
                {
                    filePath = "GettingStarted.md";
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(info.Folder))
                        filePath = $"{info.MenuGuide}/{info.Features}.md";
                    else filePath = $"{info.MenuGuide}/{info.Folder}/{info.Features}.md";

                    if (!string.IsNullOrWhiteSpace(info.Path))
                        filePath += $"#{info.Path}";
                }

                return BrowserURL.NavigateBrowser($"{baseUrl}/{filePath}");
            }
            catch (Exception ex)
            {
                return new OverallResult
                {
                    Result = false,
                    Messenger = ex.Message
                };
            }
        }

    }
}
