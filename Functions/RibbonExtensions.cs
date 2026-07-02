namespace AddinTemplate2026
{
	internal static class RibbonExtensions
	{
		// Agrega varios PushButtonData a un mismo PulldownButton en una sola llamada.
		// La API de Revit solo permite AddPushButton uno por uno, esto solo itera por conveniencia.
		internal static void AddPushButtons(this PulldownButton pulldown, params PushButtonData[] buttons)
		{
			foreach (var button in buttons)
				pulldown.AddPushButton(button);
		}
	}
}
