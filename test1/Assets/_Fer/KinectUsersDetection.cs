using UnityEngine;
using System.Collections;

public class KinectUsersDetection : MonoBehaviour, KinectGestures.GestureListenerInterface
{

	public PlayerEffectsController p1=null;
	public PlayerEffectsController p2=null;
	public KeyCode teclaReset=KeyCode.None;

	// Use this for initialization
	void Start () {
	}

	void Update() {
		if (Input.GetKeyDown (teclaReset)) {
			if (p1!=null) p1.setDetected(false);
			if (p2!=null) p2.setDetected(false);
			UserDetected(0,0);
		}
	}

	public void UserDetected(uint userId, int userIndex)
	{
		// as an example - detect these user specific gestures
		KinectManager manager = KinectManager.Instance;
		Debug.Log ("DETECTED: "+userId+" (p1:"+manager.GetPlayer1ID()+" p2:"+manager.GetPlayer2ID()+")");
		if (manager.GetPlayer1ID()>0 && p1!=null) {
			p1.setDetected(true);
		}
		if (manager.GetPlayer2ID()>0 && p2!=null) {
			p2.setDetected(true);
		}
	}
	
	public void UserLost(uint userId, int userIndex)
	{
		KinectManager manager = KinectManager.Instance;
		Debug.Log ("LOST: "+userId+" (p1:"+manager.GetPlayer1ID()+" p2:"+manager.GetPlayer2ID()+")");
		if (manager.GetPlayer1ID()==0 && p1!=null) {
			p1.setDetected(false);
		}
		if (manager.GetPlayer2ID()==0 && p2!=null) {
			p2.setDetected(false);
		}
	}

	public void GestureInProgress(uint userId, int userIndex, KinectGestures.Gestures gesture, 
	                              float progress, KinectWrapper.SkeletonJoint joint, Vector3 screenPos) {}
	public bool GestureCompleted (uint userId, int userIndex, KinectGestures.Gestures gesture, 
	                              KinectWrapper.SkeletonJoint joint, Vector3 screenPos) {return true;}
	public bool GestureCancelled (uint userId, int userIndex, KinectGestures.Gestures gesture, 
	                              KinectWrapper.SkeletonJoint joint) {return true;}

}
