using UnityEngine;

public class Projectil : MonoBehaviour
{

    public GameObject go_efecte;
    public float f_temps = 3f;
    public float f_velocitat;

	AudioSource audioSource;	

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
	    f_velocitat = PlayerPrefs.GetFloat("WandVelocidadProyectil", 5f);
        GetComponent<Rigidbody>().linearVelocity = transform.forward * f_velocitat;
        audioSource = GetComponent<AudioSource>();
        Invoke("Temps_superat", f_temps);
    }

    void Temps_superat()
    {
        Destroy(gameObject);
    }

    private void OnCollisionEnter(Collision collision)
    {
		if (audioSource.isPlaying) {
			return;
		}

		transform.localScale = Vector3.zero;
    	audioSource.Play();

        Instantiate(go_efecte, transform.position,transform.rotation);
    	Destroy(gameObject, audioSource.clip.length);
    }


    private void OnDestroy()
    {
    	// noop
    }
}
