using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Rigidbody playerRb;
    private GameObject focalPoint;

    private bool hasPowerup = false;

    [SerializeField] private float speed = 10f;
    [SerializeField] private float gravityModifier = 1.5f;
    [SerializeField] private float powerupDuration = 7f;
    [SerializeField] private float powerupStrength = 15f;
    [SerializeField] private GameObject powerupIndicator;

    void Start()
    {
        playerRb = GetComponent<Rigidbody>();
        focalPoint = GameObject.Find("Focal Point");

        Physics.gravity *= gravityModifier;

        powerupIndicator.SetActive(false);
    }

    void Update()
    {
        float verticalInput = Input.GetAxis("Vertical");

        Vector3 direction = focalPoint.transform.forward;
        playerRb.AddForce(direction * verticalInput * speed);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Powerup"))
        {
            hasPowerup = true;
            powerupIndicator.SetActive(true);

            Destroy(other.gameObject);

            StartCoroutine(PowerupCountdownRoutine());
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (hasPowerup && collision.gameObject.CompareTag("Enemy"))
        {
            Rigidbody enemyRb = collision.gameObject.GetComponent<Rigidbody>();

            Vector3 awayFromPlayer = collision.gameObject.transform.position - transform.position;

            enemyRb.AddForce(awayFromPlayer.normalized * powerupStrength, ForceMode.Impulse);
        }
    }

    private IEnumerator PowerupCountdownRoutine()
    {
        yield return new WaitForSeconds(powerupDuration);

        hasPowerup = false;
        powerupIndicator.SetActive(false);
    }
}