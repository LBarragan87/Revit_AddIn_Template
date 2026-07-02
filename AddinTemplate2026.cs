global using TaskDialog = Autodesk.Revit.UI.TaskDialog;
global using System;
global using System.Collections.Generic;
global using System.Linq;
global using System.Text;
global using System.Threading.Tasks;
global using Autodesk.Revit.Attributes;
global using Autodesk.Revit.DB;
global using Autodesk.Revit.DB.Plumbing;
global using Autodesk.Revit.UI;
global using Winforms = System.Windows.Forms;
global using System;
global using System.Collections.Generic;
global using System.Linq;
global using System.IO;
global using System.Reflection;
global using Autodesk.Revit.UI;
global using System.Threading.Tasks;
global using System.Drawing;
global using WindowPoint = System.Drawing.Point;
global using Autodesk.Revit.DB.Electrical;


namespace AddinTemplate2026
{
	public partial class AddinTemplate2026
	{
		public const string Creator = "";
		public const string Version = "";
		public const int myDecimals = 4;

		private static ExternalCommandData commandData = null!;
		public static UIDocument uidoc(ExternalCommandData data) => (commandData = data).Application.ActiveUIDocument;
		public static Document doc => commandData.Application.ActiveUIDocument.Document;
		private static string? _language;
		public static String CurrentLanguage => _language ??= doc.Application.Language.ToString();
		public static void SetLanguage(string language) => _language = language;


	}
}