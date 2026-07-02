namespace AddinTemplate2026
{
	public partial class AddinTemplate2026
	{
		[Transaction(TransactionMode.Manual)]
		public class Button3 : IExternalCommand
		{
			public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
			{
				uidoc(commandData);
				System.Diagnostics.Debug.Print("Button 3 Pressed");


				return Result.Succeeded;
			}
		}
	}
}
