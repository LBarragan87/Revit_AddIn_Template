using Autodesk.Revit.UI.Selection;

namespace AddinTemplate2026
{
	public partial class AddinTemplate2026
	{
		internal static Element UIPickObject(String prompt)
		{
			Reference pickedObject = uidoc(commandData).Selection.PickObject(ObjectType.Element, prompt);
			ElementId thisElementId = pickedObject.ElementId;
			Element thisElement = doc.GetElement(thisElementId);
			return thisElement;
		}
	}
}