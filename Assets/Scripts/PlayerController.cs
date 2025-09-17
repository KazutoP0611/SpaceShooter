using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] float speed;
    [SerializeField] float minXPos;
    [SerializeField] float maxXPos;
    [SerializeField] float minYPos;
    [SerializeField] float maxYPos;

    [Header("Audio")]
    [SerializeField] AudioClip hitAudio;
    [SerializeField] AudioClip destroyAudio;
    [SerializeField] AudioClip getSound;

    [Header("Animator Settings")]
    [SerializeField] string unbeatableString;
    [SerializeField] string starUnbeatableString;
    [SerializeField] float unbeatableDuration;
    [SerializeField] float starUnbeatableDuration;

    private BulletShooter bulletShooter;

    private TextMeshProUGUI text;
    private GameController gameController;
    private AudioSource audioSource;
    private Collider2D col;
    private Animator anim;
    private bool unbeatable = false;
    public float miX, maX, miY, maY;

    Coroutine unbeatableCoroutine;
    Coroutine starUnbeatableCoroutine;

    private void Awake()
    {
        gameController = FindFirstObjectByType<GameController>();
        bulletShooter = GetComponent<BulletShooter>();
        audioSource = GetComponent<AudioSource>();
        col = GetComponent<Collider2D>();
        anim = GetComponent<Animator>();
    }

    private void Start()
    {
        GetMoveLimit();
    }

    // Update is called once per frame
    void Update()
    {
        CheckMove();
    }

    void CheckMove()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        if (horizontal != 0 || vertical != 0)
        {
            //transform.position = new Vector3(
            //    Mathf.Clamp(transform.position.x + horizontal * speed * Time.deltaTime, minXPos, maxXPos),
            //    Mathf.Clamp(transform.position.y + vertical * speed * Time.deltaTime, minYPos, maxYPos)
            //);

            //transform.position = new Vector3(
            //    Mathf.Clamp(transform.position.x + horizontal * speed * Time.deltaTime, miX, maX),
            //    Mathf.Clamp(transform.position.y + vertical * speed * Time.deltaTime, miY, maY)
            //);

            transform.position = new Vector2(
                transform.position.x + horizontal * speed * Time.deltaTime,
                transform.position.y + vertical * speed * Time.deltaTime
            );

            Vector2 pos = transform.position;
            if (pos.x < miX) pos.x = miX;
            if (pos.x > maX) pos.x = maX;
            if (pos.y < miY) pos.y = miY;
            if (pos.y > maY) pos.y = maY;

            transform.position = pos;
        }
        
    }

    private void GetMoveLimit()
    {
        Vector2 bottomLeftCorner = Camera.main.ViewportToWorldPoint(new Vector2(0.28f, 0));
        Vector2 topRightCorner = Camera.main.ViewportToWorldPoint(new Vector2(0.72f, 1));

        float playerWidth = GetComponent<SpriteRenderer>().bounds.size.x;
        float playerHeight = GetComponent<SpriteRenderer>().bounds.size.y;

        miX = bottomLeftCorner.x + playerWidth / 2;
        maX = topRightCorner.x - playerWidth / 2;
        miY = bottomLeftCorner.y + playerHeight / 2;
        maY = topRightCorner.y - playerHeight / 2;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        //collision.gameObject.transform.localScale *= 3;
        //gameObject.SetActive(false);
        ////Destroy(gameObject);

        //Invoke("Restart", 2);

        if ((collision.collider.CompareTag("Enemy") || collision.collider.CompareTag("Bullet")) && unbeatable == false)
        {
            audioSource.PlayOneShot(hitAudio);
            TriggerUnbeatable();

            Destroy(collision.gameObject);
            gameController.UpdatePlayerHealth(-1);

            bulletShooter.SetPowerUp(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("PlayerHealth"))
        {
            audioSource.PlayOneShot(getSound);
            Destroy(collision.gameObject);
            gameController.UpdatePlayerHealth(1);
        }

        if (collision.CompareTag("EarthHealth"))
        {
            audioSource.PlayOneShot(getSound);
            Destroy(collision.gameObject);
            gameController.UpdateEarthHealth(1);
        }

        if (collision.CompareTag("Star"))
        {
            audioSource.PlayOneShot(getSound);

            Destroy(collision.gameObject);
            TriggerStarUnbeatable();
            gameController.SetStarSound(true);
        }

        if (collision.CompareTag("BulletPowerUp"))
        {
            audioSource.PlayOneShot(getSound);
            Destroy(collision.gameObject);

            bulletShooter.SetPowerUp(true);
        }
    }

    private void TriggerUnbeatable()
    {
        if (starUnbeatableCoroutine != null)
            StopCoroutine(starUnbeatableCoroutine);

        unbeatable = true;

        if (unbeatableCoroutine != null)
            StopCoroutine(unbeatableCoroutine);

        unbeatableCoroutine = StartCoroutine(Unbeatable());
    }

    private void TriggerStarUnbeatable()
    {
        if (unbeatableCoroutine != null)
            StopCoroutine(unbeatableCoroutine);

        anim.SetBool(unbeatableString, false);
        unbeatable = true;

        if (starUnbeatableCoroutine != null)
            StopCoroutine(starUnbeatableCoroutine);

        starUnbeatableCoroutine = StartCoroutine(StarUnbeatable());
    }

    IEnumerator Unbeatable()
    {
        anim.SetBool(unbeatableString, true);

        yield return new WaitForSeconds(unbeatableDuration);

        unbeatable = false;
        anim.SetBool(unbeatableString, false);
    }

    IEnumerator StarUnbeatable()
    {
        anim.SetBool(starUnbeatableString, true);

        yield return new WaitForSeconds(starUnbeatableDuration);

        unbeatable = false;
        anim.SetBool(starUnbeatableString, false);

        gameController.UnbeatableFinished();
    }

    public void Died()
    {
        audioSource.PlayOneShot(destroyAudio);

        col.enabled = false;
        GetComponent<SpriteRenderer>().enabled = false;
    }

    void Restart()
    {
        SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex, LoadSceneMode.Single);
    }
}
