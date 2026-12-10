using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Windows;
using Plugin.Maui.UITestHelpers.Core;

namespace Plugin.Maui.UITestHelpers.Appium
{
	/// <summary>
	/// A Windows app, automated with the Appium WinCore driver (appium-wincore-driver), which uses UI Automation
	/// directly instead of WinAppDriver, and offers the content of WebView2 controls as webview contexts.
	/// </summary>
	public class AppiumWindowsApp : AppiumApp, IWindowsApp
	{
		public AppiumWindowsApp(Uri remoteAddress, IConfig config)
			: base(new WincoreDriver(remoteAddress, GetOptions(config)), config)
		{
			_commandExecutor.AddCommandGroup(new AppiumWindowsContextMenuActions(this));
			_commandExecutor.AddCommandGroup(new AppiumWindowsThemeChangeAction());
		}

		public override ApplicationState AppState
		{
			get
			{
				try
				{
					_ = _driver.CurrentWindowHandle;
					return ApplicationState.Running;
				}
				catch (NoSuchWindowException)
				{
					return ApplicationState.NotRunning;
				}
			}
		}

#nullable disable
		public override IUIElement FindElement(string id)
		{
			return Query.ByAccessibilityId(id).FirstOrDefault();
		}
#nullable enable

		public override IReadOnlyCollection<IUIElement> FindElements(string id)
		{
			return Query.ByAccessibilityId(id);
		}

		private static AppiumOptions GetOptions(IConfig config)
		{
			config.SetProperty("PlatformName", "Windows");
			config.SetProperty("AutomationName", "Wincore");
			config.SetProperty("DeviceName", "WindowsPC");

			var options = new AppiumOptions();
			SetGeneralAppiumOptions(config, options);

			// Offers the pages of WebView2 controls as webview contexts; the driver opens the remote debugging port
			// of the app it launches itself. Can be turned off through the AdditionalCapabilities config property.
			options.AddAdditionalAppiumOption("webviewEnabled", true);

			SetAdditionalAppiumOptions(config, options);
			return options;
		}
	}
}
