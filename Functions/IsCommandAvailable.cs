namespace AddinTemplate2026
{
	public partial class AddinTemplate2026
	{
		// Disponibilidad: el botón solo está habilitado dentro del editor de familias, no en proyectos.
		public class FamilyDocumentAvailability : IExternalCommandAvailability
		{
			public bool IsCommandAvailable(UIApplication applicationData, CategorySet selectedCategories)
			{
				return applicationData?.ActiveUIDocument?.Document?.IsFamilyDocument == true;
			}
		}


		public class FamilyDocumentUnAvailability : IExternalCommandAvailability
		{
			public bool IsCommandAvailable(UIApplication applicationData, CategorySet selectedCategories)
			{
				return applicationData?.ActiveUIDocument?.Document?.IsFamilyDocument == false;
			}
		}
	}
}