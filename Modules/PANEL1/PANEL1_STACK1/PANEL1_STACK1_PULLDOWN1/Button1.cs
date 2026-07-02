namespace AddinTemplate2026
{
	public partial class AddinTemplate2026
	{
		[Transaction(TransactionMode.Manual)]
		public class Button1 : IExternalCommand
		{
			public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
			{
				uidoc(commandData);
				IList<Element> nuevoFiltro = new FilteredElementCollector(doc).OfCategory(BuiltInCategory.OST_Walls).WhereElementIsElementType().ToElements();
				System.Diagnostics.Debug.Print("Button 1 Pressed");

				
				return Result.Succeeded;
			}
		}
	}
}
