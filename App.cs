namespace AddinTemplate2026
{
	public partial class AddinTemplate2026 : IExternalApplication
	{
		public Result OnStartup(UIControlledApplication application)
		{
			// En OnStartup no existe un documento activo, así que el idioma se toma
			// de ControlledApplication y se guarda para reutilizarlo en CurrentLanguage.
			SetLanguage(application.ControlledApplication.Language.ToString());

			const string tabName = "AddinTemplate2026";
			application.CreateRibbonTab(tabName);
			var assemblyPath = Assembly.GetExecutingAssembly().Location;
			

			// Cada panel se construye en su propio archivo dentro de la carpeta "App Panels".
			BuildPanel1(application, tabName, assemblyPath);

			return Result.Succeeded;
		}

		public Result OnShutdown(UIControlledApplication application)
		{
			return Result.Succeeded;
		}
	}
}