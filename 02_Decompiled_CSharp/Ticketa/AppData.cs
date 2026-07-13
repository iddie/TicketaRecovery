using DPFP;

namespace Ticketa;

public class AppData
{
	public delegate void OnChangeEventHandler();

	public const int MaxFingers = 4;

	public string StaffId;

	public int EnrolledFingersMask;

	public int MaxEnrollFingerCount;

	public bool IsEventHandlerSucceeds;

	public bool IsFeatureSetMatched;

	public int FalseAcceptRate;

	public Template[] Templates;

	public event OnChangeEventHandler OnChange;

	public AppData()
	{
		StaffId = "";
		EnrolledFingersMask = 0;
		MaxEnrollFingerCount = 4;
		IsEventHandlerSucceeds = true;
		IsFeatureSetMatched = false;
		FalseAcceptRate = 0;
		Templates = new Template[4];
	}

	public void Update()
	{
		OnChange?.Invoke();
	}
}
