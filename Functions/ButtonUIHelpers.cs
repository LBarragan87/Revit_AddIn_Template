namespace AddinTemplate2026
{
	public partial class AddinTemplate2026
	{
				private static System.Windows.Media.Imaging.BitmapSource? LoadEmbeddedImage(string resourceFileName, int size, bool markAsNew = false)
		{
			var assembly = Assembly.GetExecutingAssembly();
			var resourceName = assembly.GetManifestResourceNames()
				.FirstOrDefault(name => name.EndsWith(resourceFileName, StringComparison.OrdinalIgnoreCase));
			if (resourceName == null)
				return null;

			using var stream = assembly.GetManifestResourceStream(resourceName);
			if (stream == null)
				return null;

			var source = new System.Windows.Media.Imaging.BitmapImage();
			source.BeginInit();
			source.StreamSource = stream;
			source.CacheOption = System.Windows.Media.Imaging.BitmapCacheOption.OnLoad;
			source.EndInit();

			// Rerenderizamos a un tamaño exacto a 96 DPI para ignorar el DPI del PNG original,
			// que es lo que hace que Revit muestre iconos con tamaños incorrectos.
			var visual = new System.Windows.Media.DrawingVisual();
			using (var context = visual.RenderOpen())
			{
				context.DrawImage(source, new System.Windows.Rect(0, 0, size, size));
				if (markAsNew)
					DrawNewBadge(context, size);
			}

			var target = new System.Windows.Media.Imaging.RenderTargetBitmap(
				size, size, 96, 96, System.Windows.Media.PixelFormats.Pbgra32);
			target.Render(visual);
			target.Freeze();
			return target;
		}

		// Dibuja un indicador "NUEVO" (punto naranja) en la esquina superior derecha del icono.
		private static void DrawNewBadge(System.Windows.Media.DrawingContext context, int size)
		{
			double radius = size * 0.28;
			var center = new System.Windows.Point(size - radius, radius);
			var fill = new System.Windows.Media.SolidColorBrush(
				System.Windows.Media.Color.FromRgb(0xF5, 0x7C, 0x00));
			var border = new System.Windows.Media.Pen(
				new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.White),
				System.Math.Max(1.0, size * 0.06));
			context.DrawEllipse(fill, border, center, radius, radius);
		}

		// Contexto en el que un botón está disponible dentro de Revit.
		private enum ButtonScope
		{
			Project, // Solo en proyectos      -> FamilyDocumentUnAvailability
			Family,  // Solo en familias       -> FamilyDocumentAvailability
			Both     // Proyectos y familias   -> sin restricción de disponibilidad
		}

		// Devuelve true si la fecha de creación (formato dd/MM/yyyy) está dentro de los últimos "daysThreshold" días.
		// Si la fecha es nula, vacía o inválida, o ya pasó el umbral, devuelve false.
		private static bool IsMarkedAsNew(string? createdDate, int daysThreshold = 10)
		{
			if (string.IsNullOrWhiteSpace(createdDate))
				return false;

			if (!DateTime.TryParseExact(
					createdDate,
					"dd/MM/yyyy",
					System.Globalization.CultureInfo.InvariantCulture,
					System.Globalization.DateTimeStyles.None,
					out var created))
				return false;

			return (DateTime.Today - created.Date).TotalDays <= daysThreshold;
		}

		// Crea un PushButtonData completo en una sola llamada: constructor, icono (Image/LargeImage),
		// disponibilidad según el contexto, tooltip/descripción (autor y versión) y marca de NUEVO
		// calculada a partir de la fecha de creación.
		private static PushButtonData ConfigurePushButton(
			string name,
			string text,
			string assemblyPath,
			string className,
			string imageFileName,
			ButtonScope scope = ButtonScope.Both,
			string? createdDate = null,
			int imageSize = 16,
			string? toolTip = null,
			string? longDescription = null)
		{
			bool isNew = IsMarkedAsNew(createdDate);

			var button = new PushButtonData(name, text, assemblyPath, className)
			{
				Image = LoadEmbeddedImage(imageFileName, imageSize, markAsNew: isNew),
				LargeImage = LoadEmbeddedImage(imageFileName, imageSize, markAsNew: isNew)
			};

			switch (scope)
			{
				case ButtonScope.Project:
					button.AvailabilityClassName = "AddinTemplate2026.AddinTemplate2026+FamilyDocumentUnAvailability";
					break;
				case ButtonScope.Family:
					button.AvailabilityClassName = "AddinTemplate2026.AddinTemplate2026+FamilyDocumentAvailability";
					break;
				// ButtonScope.Both: sin AvailabilityClassName -> disponible en ambos contextos.
			}

			SetButtonInfo(button, toolTip, Creator, longDescription, Version, isNew);

			return button;
		}

		// Obtiene el PulldownButton del stack en el índice indicado y le asigna su icono (Image y LargeImage).
		private static PulldownButton ConfigurePulldownButton(IList<RibbonItem> stack, int index, string imageFileName)
		{
			var button = (PulldownButton)stack[index];
			var image = LoadEmbeddedImage(imageFileName, 16);
			button.Image = image;
			button.LargeImage = image;
			return button;
		}

		// Configura el tooltip, descripción larga (con autor y versión) y antepone "NUEVO - "
		// al tooltip cuando el botón está marcado como nuevo. Se llama internamente desde ConfigurePushButton.
		private static void SetButtonInfo(
			PushButtonData button,
			string? toolTip,
			string? author,
			string? longDescription,
			string? version,
			bool isNew)
		{
			if (!string.IsNullOrWhiteSpace(toolTip))
				button.ToolTip = isNew ? "NUEVO - " + toolTip : toolTip;

			var sb = new System.Text.StringBuilder();
			if (!string.IsNullOrWhiteSpace(longDescription))
			{
				sb.AppendLine(longDescription);
				sb.AppendLine();
			}
			if (!string.IsNullOrWhiteSpace(version))
				sb.AppendLine("Versión: " + version);
			if (!string.IsNullOrWhiteSpace(author))
				sb.Append("Autor(es): " + author);

			if (sb.Length > 0)
				button.LongDescription = sb.ToString();
		}

	}
}
