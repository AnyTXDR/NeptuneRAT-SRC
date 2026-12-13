using System;
using System.CodeDom.Compiler;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.ApplicationServices;

namespace NeptuneRAT.My
{
	[GeneratedCode("MyTemplate", "11.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	internal class MyApplication : WindowsFormsApplicationBase
	{
		[MethodImpl(MethodImplOptions.NoOptimization)]

		[STAThread]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static void Main(string[] args)
		{
			Application.SetCompatibleTextRenderingDefault(WindowsFormsApplicationBase.UseCompatibleTextRendering);
			MyProject.MyApplication_0.Run(args);
		}

		public MyApplication()
			: base(AuthenticationMode.Windows)
		{
			IsSingleInstance = false;
			EnableVisualStyles = true;
			SaveMySettingsOnExit = true;
			ShutdownStyle = ShutdownMode.AfterMainFormCloses;
		}

		protected override void OnCreateMainForm()
		{
			MainForm = MyProject.MyForms_0.Login;
		}

		protected override bool OnInitialize(ReadOnlyCollection<string> commandLineArgs)
		{
			MinimumSplashScreenDisplayTime = 0;
			return base.OnInitialize(commandLineArgs);
		}
	}
}
