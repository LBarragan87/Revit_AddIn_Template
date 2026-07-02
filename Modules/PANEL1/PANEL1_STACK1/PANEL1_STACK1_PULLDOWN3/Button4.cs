namespace AddinTemplate2026
{
	public partial class AddinTemplate2026
	{
		[Transaction(TransactionMode.Manual)]
		public class Button4 : IExternalCommand
		{
			public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
			{
				uidoc(commandData);
				System.Diagnostics.Debug.Print("Button 4 Pressed");


				return Result.Succeeded;
			}
		}
	}
}
