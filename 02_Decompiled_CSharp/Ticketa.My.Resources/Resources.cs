using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Resources;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Ticketa.My.Resources;

[StandardModule]
[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "17.0.0.0")]
[DebuggerNonUserCode]
[CompilerGenerated]
[HideModuleName]
internal sealed class Resources
{
	private static ResourceManager resourceMan;

	private static CultureInfo resourceCulture;

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static ResourceManager ResourceManager
	{
		get
		{
			if (object.ReferenceEquals(resourceMan, null))
			{
				resourceMan = new ResourceManager("Ticketa.Resources", typeof(Resources).Assembly);
			}
			return resourceMan;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static CultureInfo Culture
	{
		get
		{
			return resourceCulture;
		}
		set
		{
			resourceCulture = value;
		}
	}

	internal static Bitmap background => (Bitmap)RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("background", resourceCulture));

	internal static UnmanagedMemoryStream beep => ResourceManager.GetStream("beep", resourceCulture);

	internal static Bitmap enrollfinger => (Bitmap)RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("enrollfinger", resourceCulture));

	internal static Bitmap fidson => (Bitmap)RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("fidson", resourceCulture));

	internal static Bitmap index_image => (Bitmap)RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("index_image", resourceCulture));

	internal static Bitmap logout => (Bitmap)RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("logout", resourceCulture));

	internal static Bitmap printticket => (Bitmap)RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("printticket", resourceCulture));

	internal static Bitmap thumb_image => (Bitmap)RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("thumb_image", resourceCulture));

	internal static Bitmap ticketa => (Bitmap)RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("ticketa", resourceCulture));
}
