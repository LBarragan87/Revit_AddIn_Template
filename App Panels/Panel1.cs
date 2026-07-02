namespace AddinTemplate2026
{
	public partial class AddinTemplate2026
	{
		// Construye el PANEL1 completo: crea los botones, el layout (stacks/pulldowns)
		// y agrega cada botón a su pulldown correspondiente.
		private void BuildPanel1(UIControlledApplication application, string tabName, string assemblyPath)
		{
			// ----------------------------- BOTONES DE ADDIN -----------------------------
			// **** PANEL1 ** //
			// **** PANEL1_STACK1 *** //
			// **** PANEL1_STACK1_PULLDOWN1 - BUTTON1 *** //
			var Button1_Button = ConfigurePushButton(
				"NameButton1",
				CurrentLanguage == "Spanish" ? (String)"BOTON1" : (String)"BOTON1",
				assemblyPath,
				"AddinTemplate2026.AddinTemplate2026+Button1",
				"no_icon.png",
				scope: ButtonScope.Project,
				createdDate: "02/07/2026",
				toolTip: "ToolTip Boton 1");


			// **** PANEL1_STACK1_PULLDOWN2 - BUTTON2 *** //
			var Button2_Button = ConfigurePushButton(
				"NameButton2",
				CurrentLanguage == "Spanish" ? (String)"BOTON2" : (String)"BOTON2",
				assemblyPath,
				"AddinTemplate2026.AddinTemplate2026+Button2",
				"no_icon.png",
				scope: ButtonScope.Both,
				createdDate: "02/07/2026",
				toolTip: "ToolTip Boton 2");



			// **** PANEL1_STACK1_PULLDOWN3 - BUTTON3 *** //
			var Button3_Button = ConfigurePushButton(
				"NameButton3",
				CurrentLanguage == "Spanish" ? (String)"BOTON3" : (String)"BOTON3",
				assemblyPath,
				"AddinTemplate2026.AddinTemplate2026+Button3",
				"no_icon.png",
				scope: ButtonScope.Family,
				createdDate: "02/07/2026",
				toolTip: "ToolTip Boton 3");

			var Button4_Button = ConfigurePushButton(
				"NameButton4",
				CurrentLanguage == "Spanish" ? (String)"BOTON4" : (String)"BOTON4",
				assemblyPath,
				"AddinTemplate2026.AddinTemplate2026+Button4",
				"no_icon.png",
				scope: ButtonScope.Family,
				createdDate: "02/07/2026",
				toolTip: "ToolTip Boton 4");	


			// ----------------------------- LAYOUT DE ADDIN -----------------------------
			// PANEL1
			// PANEL1_STACK1
			var Panel1_Stack1_Pulldown1 = new PulldownButtonData("Stack1_Pulldown1", CurrentLanguage == "Spanish" ? (String)"Stack1_Pulldown1" : (String)"Stack1_Pulldown1");
			var Panel1_Stack1_Pulldown2 = new PulldownButtonData("Stack1_Pulldown2", CurrentLanguage == "Spanish" ? (String)"Stack1_Pulldown2" : (String)"Stack1_Pulldown2");
			var Panel1_Stack1_Pulldown3 = new PulldownButtonData("Stack1_Pulldown3", CurrentLanguage == "Spanish" ? (String)"Stack1_Pulldown3" : (String)"Stack1_Pulldown3");

			var Panel1 = application.CreateRibbonPanel(tabName, CurrentLanguage == "Spanish" ? (String)"PANEL1" : (String)"PANEL1");
			var Panel1Stack1 = Panel1.AddStackedItems(
				Panel1_Stack1_Pulldown1, Panel1_Stack1_Pulldown2, Panel1_Stack1_Pulldown3
			);



			var Panel1_Stack1_Pulldown1Button = ConfigurePulldownButton(Panel1Stack1, 0, "no_icon.png");
			var Panel1_Stack1_Pulldown2Button = ConfigurePulldownButton(Panel1Stack1, 1, "no_icon.png");
			var Panel1_Stack1_Pulldown3Button = ConfigurePulldownButton(Panel1Stack1, 2, "no_icon.png");



			// ----------------------------- ADDING BUTTONS -----------------------------
			// DB - Categories Information

			Panel1_Stack1_Pulldown1Button.AddPushButton(Button1_Button);

			// DB - Diameters

			Panel1_Stack1_Pulldown2Button.AddPushButton(Button2_Button);


			// DB - Elements
			Panel1_Stack1_Pulldown3Button.AddPushButtons(Button3_Button, Button4_Button);
		}
	}
}
