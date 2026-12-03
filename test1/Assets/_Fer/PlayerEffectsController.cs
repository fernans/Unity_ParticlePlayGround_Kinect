using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using ParticlePlayground;

public class PlayerEffectsController : MonoBehaviour {
	
	public SkinnedMeshRenderer mesh=null;
	public PlaygroundParticlesC bolas=null;
	public PlaygroundParticlesC follow=null;
	public PlaygroundParticlesC bolasDrop=null;

	private bool alreadyDetected = false;

	// Use this for initialization
	void Start () {
		if (mesh != null) mesh.enabled = false;
		if (bolas != null) bolas.Emit(false);
	}
	
	// Update is called once per frame
	void Update () {
	
	}

	public void setDetected(bool detectado) {
		if (detectado == alreadyDetected)
						return;	// nada ha cambiado

		if (!detectado) {
			Debug.Log("    LOST: "+gameObject.name);
			// hacer caerse las bolas
			ManipulatorObjectC manipulator = PlaygroundC.GetManipulator(0, follow);
			Debug.Log("tengo manipulador: "+manipulator);
			List<PlaygroundEventParticle> manipulatorParticles = manipulator.GetParticles();
			Debug.Log("tengo sus particulas: "+manipulatorParticles.Count);
			foreach (PlaygroundEventParticle particle in manipulatorParticles) {
				bolasDrop.Emit(1, particle.position, new Vector3(-0.5f,0,-0.5f),new Vector3(0.5f,1,0.5f), particle.color);
				follow.Kill (particle.particleId);
			}
		} else {
			Debug.Log("    FOUND: "+gameObject.name);
		}
		//if (mesh != null) mesh.enabled = detectado;
		if (bolas != null) bolas.Emit(detectado);
		alreadyDetected = detectado;
	}
}
